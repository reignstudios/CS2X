// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>NEON (Advanced SIMD). IsSupported is true in a build with "--simd-level armv8-a" and up.</summary>
    [CS2X.NativeFeature("intrinsics-arm-advsimd")]
    public abstract class AdvSimd : ArmBase
    {
        internal AdvSimd() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_AdvSimd_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v64i16")]
        public static extern Vector64<ushort> Abs(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v64i32")]
        public static extern Vector64<uint> Abs(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v64i8")]
        public static extern Vector64<byte> Abs(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v64f32")]
        public static extern Vector64<float> Abs(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareGreaterThan_v128f32_v128f32")]
        public static extern Vector128<float> AbsoluteCompareGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareGreaterThan_v64f32_v64f32")]
        public static extern Vector64<float> AbsoluteCompareGreaterThan(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareGreaterThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> AbsoluteCompareGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareGreaterThanOrEqual_v64f32_v64f32")]
        public static extern Vector64<float> AbsoluteCompareGreaterThanOrEqual(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareLessThan_v128f32_v128f32")]
        public static extern Vector128<float> AbsoluteCompareLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareLessThan_v64f32_v64f32")]
        public static extern Vector64<float> AbsoluteCompareLessThan(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareLessThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> AbsoluteCompareLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteCompareLessThanOrEqual_v64f32_v64f32")]
        public static extern Vector64<float> AbsoluteCompareLessThanOrEqual(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v64u8_v64u8")]
        public static extern Vector64<byte> AbsoluteDifference(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v64i16_v64i16")]
        public static extern Vector64<ushort> AbsoluteDifference(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v64i32_v64i32")]
        public static extern Vector64<uint> AbsoluteDifference(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v64i8_v64i8")]
        public static extern Vector64<byte> AbsoluteDifference(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v64f32_v64f32")]
        public static extern Vector64<float> AbsoluteDifference(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v64u16_v64u16")]
        public static extern Vector64<ushort> AbsoluteDifference(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v64u32_v64u32")]
        public static extern Vector64<uint> AbsoluteDifference(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v128u8_v128u8_v128u8")]
        public static extern Vector128<byte> AbsoluteDifferenceAdd(Vector128<byte> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> AbsoluteDifferenceAdd(Vector128<short> addend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> AbsoluteDifferenceAdd(Vector128<int> addend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v128i8_v128i8_v128i8")]
        public static extern Vector128<sbyte> AbsoluteDifferenceAdd(Vector128<sbyte> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> AbsoluteDifferenceAdd(Vector128<ushort> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> AbsoluteDifferenceAdd(Vector128<uint> addend, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v64u8_v64u8_v64u8")]
        public static extern Vector64<byte> AbsoluteDifferenceAdd(Vector64<byte> addend, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> AbsoluteDifferenceAdd(Vector64<short> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> AbsoluteDifferenceAdd(Vector64<int> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v64i8_v64i8_v64i8")]
        public static extern Vector64<sbyte> AbsoluteDifferenceAdd(Vector64<sbyte> addend, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> AbsoluteDifferenceAdd(Vector64<ushort> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceAdd_v64u32_v64u32_v64u32")]
        public static extern Vector64<uint> AbsoluteDifferenceAdd(Vector64<uint> addend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLower_v64u8_v64u8")]
        public static extern Vector128<ushort> AbsoluteDifferenceWideningLower(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLower_v64i16_v64i16")]
        public static extern Vector128<uint> AbsoluteDifferenceWideningLower(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLower_v64i32_v64i32")]
        public static extern Vector128<ulong> AbsoluteDifferenceWideningLower(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLower_v64i8_v64i8")]
        public static extern Vector128<ushort> AbsoluteDifferenceWideningLower(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLower_v64u16_v64u16")]
        public static extern Vector128<uint> AbsoluteDifferenceWideningLower(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLower_v64u32_v64u32")]
        public static extern Vector128<ulong> AbsoluteDifferenceWideningLower(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLowerAndAdd_v128i16_v64i8_v64i8")]
        public static extern Vector128<short> AbsoluteDifferenceWideningLowerAndAdd(Vector128<short> addend, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLowerAndAdd_v128i32_v64i16_v64i16")]
        public static extern Vector128<int> AbsoluteDifferenceWideningLowerAndAdd(Vector128<int> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLowerAndAdd_v128i64_v64i32_v64i32")]
        public static extern Vector128<long> AbsoluteDifferenceWideningLowerAndAdd(Vector128<long> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLowerAndAdd_v128u16_v64u8_v64u8")]
        public static extern Vector128<ushort> AbsoluteDifferenceWideningLowerAndAdd(Vector128<ushort> addend, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLowerAndAdd_v128u32_v64u16_v64u16")]
        public static extern Vector128<uint> AbsoluteDifferenceWideningLowerAndAdd(Vector128<uint> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningLowerAndAdd_v128u64_v64u32_v64u32")]
        public static extern Vector128<ulong> AbsoluteDifferenceWideningLowerAndAdd(Vector128<ulong> addend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpper_v128u8_v128u8")]
        public static extern Vector128<ushort> AbsoluteDifferenceWideningUpper(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpper_v128i16_v128i16")]
        public static extern Vector128<uint> AbsoluteDifferenceWideningUpper(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpper_v128i32_v128i32")]
        public static extern Vector128<ulong> AbsoluteDifferenceWideningUpper(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpper_v128i8_v128i8")]
        public static extern Vector128<ushort> AbsoluteDifferenceWideningUpper(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpper_v128u16_v128u16")]
        public static extern Vector128<uint> AbsoluteDifferenceWideningUpper(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpper_v128u32_v128u32")]
        public static extern Vector128<ulong> AbsoluteDifferenceWideningUpper(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpperAndAdd_v128i16_v128i8_v128i8")]
        public static extern Vector128<short> AbsoluteDifferenceWideningUpperAndAdd(Vector128<short> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpperAndAdd_v128i32_v128i16_v128i16")]
        public static extern Vector128<int> AbsoluteDifferenceWideningUpperAndAdd(Vector128<int> addend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpperAndAdd_v128i64_v128i32_v128i32")]
        public static extern Vector128<long> AbsoluteDifferenceWideningUpperAndAdd(Vector128<long> addend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpperAndAdd_v128u16_v128u8_v128u8")]
        public static extern Vector128<ushort> AbsoluteDifferenceWideningUpperAndAdd(Vector128<ushort> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpperAndAdd_v128u32_v128u16_v128u16")]
        public static extern Vector128<uint> AbsoluteDifferenceWideningUpperAndAdd(Vector128<uint> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifferenceWideningUpperAndAdd_v128u64_v128u32_v128u32")]
        public static extern Vector128<ulong> AbsoluteDifferenceWideningUpperAndAdd(Vector128<ulong> addend, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsSaturate_v128i16")]
        public static extern Vector128<short> AbsSaturate(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsSaturate_v128i32")]
        public static extern Vector128<int> AbsSaturate(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsSaturate_v128i8")]
        public static extern Vector128<sbyte> AbsSaturate(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsSaturate_v64i16")]
        public static extern Vector64<short> AbsSaturate(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsSaturate_v64i32")]
        public static extern Vector64<int> AbsSaturate(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsSaturate_v64i8")]
        public static extern Vector64<sbyte> AbsSaturate(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsScalar_v64f64")]
        public static extern Vector64<double> AbsScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsScalar_v64f32")]
        public static extern Vector64<float> AbsScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v64u8_v64u8")]
        public static extern Vector64<byte> Add(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v64i16_v64i16")]
        public static extern Vector64<short> Add(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v64i32_v64i32")]
        public static extern Vector64<int> Add(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v64i8_v64i8")]
        public static extern Vector64<sbyte> Add(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v64f32_v64f32")]
        public static extern Vector64<float> Add(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v64u16_v64u16")]
        public static extern Vector64<ushort> Add(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v64u32_v64u32")]
        public static extern Vector64<uint> Add(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingLower_v128i16_v128i16")]
        public static extern Vector64<sbyte> AddHighNarrowingLower(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingLower_v128i32_v128i32")]
        public static extern Vector64<short> AddHighNarrowingLower(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingLower_v128i64_v128i64")]
        public static extern Vector64<int> AddHighNarrowingLower(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingLower_v128u16_v128u16")]
        public static extern Vector64<byte> AddHighNarrowingLower(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingLower_v128u32_v128u32")]
        public static extern Vector64<ushort> AddHighNarrowingLower(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingLower_v128u64_v128u64")]
        public static extern Vector64<uint> AddHighNarrowingLower(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingUpper_v64u8_v128u16_v128u16")]
        public static extern Vector128<byte> AddHighNarrowingUpper(Vector64<byte> lower, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingUpper_v64i16_v128i32_v128i32")]
        public static extern Vector128<short> AddHighNarrowingUpper(Vector64<short> lower, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingUpper_v64i32_v128i64_v128i64")]
        public static extern Vector128<int> AddHighNarrowingUpper(Vector64<int> lower, Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingUpper_v64i8_v128i16_v128i16")]
        public static extern Vector128<sbyte> AddHighNarrowingUpper(Vector64<sbyte> lower, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingUpper_v64u16_v128u32_v128u32")]
        public static extern Vector128<ushort> AddHighNarrowingUpper(Vector64<ushort> lower, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddHighNarrowingUpper_v64u32_v128u64_v128u64")]
        public static extern Vector128<uint> AddHighNarrowingUpper(Vector64<uint> lower, Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwise_v64u8_v64u8")]
        public static extern Vector64<byte> AddPairwise(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwise_v64i16_v64i16")]
        public static extern Vector64<short> AddPairwise(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwise_v64i32_v64i32")]
        public static extern Vector64<int> AddPairwise(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwise_v64i8_v64i8")]
        public static extern Vector64<sbyte> AddPairwise(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwise_v64f32_v64f32")]
        public static extern Vector64<float> AddPairwise(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> AddPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwise_v64u32_v64u32")]
        public static extern Vector64<uint> AddPairwise(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v128u8")]
        public static extern Vector128<ushort> AddPairwiseWidening(Vector128<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v128i16")]
        public static extern Vector128<int> AddPairwiseWidening(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v128i32")]
        public static extern Vector128<long> AddPairwiseWidening(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v128i8")]
        public static extern Vector128<short> AddPairwiseWidening(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v128u16")]
        public static extern Vector128<uint> AddPairwiseWidening(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v128u32")]
        public static extern Vector128<ulong> AddPairwiseWidening(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v64u8")]
        public static extern Vector64<ushort> AddPairwiseWidening(Vector64<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v64i16")]
        public static extern Vector64<int> AddPairwiseWidening(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v64i8")]
        public static extern Vector64<short> AddPairwiseWidening(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWidening_v64u16")]
        public static extern Vector64<uint> AddPairwiseWidening(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v128i16_v128i8")]
        public static extern Vector128<short> AddPairwiseWideningAndAdd(Vector128<short> addend, Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v128i32_v128i16")]
        public static extern Vector128<int> AddPairwiseWideningAndAdd(Vector128<int> addend, Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v128i64_v128i32")]
        public static extern Vector128<long> AddPairwiseWideningAndAdd(Vector128<long> addend, Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v128u16_v128u8")]
        public static extern Vector128<ushort> AddPairwiseWideningAndAdd(Vector128<ushort> addend, Vector128<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v128u32_v128u16")]
        public static extern Vector128<uint> AddPairwiseWideningAndAdd(Vector128<uint> addend, Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v128u64_v128u32")]
        public static extern Vector128<ulong> AddPairwiseWideningAndAdd(Vector128<ulong> addend, Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v64i16_v64i8")]
        public static extern Vector64<short> AddPairwiseWideningAndAdd(Vector64<short> addend, Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v64i32_v64i16")]
        public static extern Vector64<int> AddPairwiseWideningAndAdd(Vector64<int> addend, Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v64u16_v64u8")]
        public static extern Vector64<ushort> AddPairwiseWideningAndAdd(Vector64<ushort> addend, Vector64<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAdd_v64u32_v64u16")]
        public static extern Vector64<uint> AddPairwiseWideningAndAdd(Vector64<uint> addend, Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAddScalar_v64i64_v64i32")]
        public static extern Vector64<long> AddPairwiseWideningAndAddScalar(Vector64<long> addend, Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningAndAddScalar_v64u64_v64u32")]
        public static extern Vector64<ulong> AddPairwiseWideningAndAddScalar(Vector64<ulong> addend, Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningScalar_v64i32")]
        public static extern Vector64<long> AddPairwiseWideningScalar(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddPairwiseWideningScalar_v64u32")]
        public static extern Vector64<ulong> AddPairwiseWideningScalar(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingLower_v128i16_v128i16")]
        public static extern Vector64<sbyte> AddRoundedHighNarrowingLower(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingLower_v128i32_v128i32")]
        public static extern Vector64<short> AddRoundedHighNarrowingLower(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingLower_v128i64_v128i64")]
        public static extern Vector64<int> AddRoundedHighNarrowingLower(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingLower_v128u16_v128u16")]
        public static extern Vector64<byte> AddRoundedHighNarrowingLower(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingLower_v128u32_v128u32")]
        public static extern Vector64<ushort> AddRoundedHighNarrowingLower(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingLower_v128u64_v128u64")]
        public static extern Vector64<uint> AddRoundedHighNarrowingLower(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingUpper_v64u8_v128u16_v128u16")]
        public static extern Vector128<byte> AddRoundedHighNarrowingUpper(Vector64<byte> lower, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingUpper_v64i16_v128i32_v128i32")]
        public static extern Vector128<short> AddRoundedHighNarrowingUpper(Vector64<short> lower, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingUpper_v64i32_v128i64_v128i64")]
        public static extern Vector128<int> AddRoundedHighNarrowingUpper(Vector64<int> lower, Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingUpper_v64i8_v128i16_v128i16")]
        public static extern Vector128<sbyte> AddRoundedHighNarrowingUpper(Vector64<sbyte> lower, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingUpper_v64u16_v128u32_v128u32")]
        public static extern Vector128<ushort> AddRoundedHighNarrowingUpper(Vector64<ushort> lower, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddRoundedHighNarrowingUpper_v64u32_v128u64_v128u64")]
        public static extern Vector128<uint> AddRoundedHighNarrowingUpper(Vector64<uint> lower, Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v64u8_v64u8")]
        public static extern Vector64<byte> AddSaturate(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v64i16_v64i16")]
        public static extern Vector64<short> AddSaturate(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v64i32_v64i32")]
        public static extern Vector64<int> AddSaturate(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v64i8_v64i8")]
        public static extern Vector64<sbyte> AddSaturate(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v64u16_v64u16")]
        public static extern Vector64<ushort> AddSaturate(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v64u32_v64u32")]
        public static extern Vector64<uint> AddSaturate(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturateScalar_v64i64_v64i64")]
        public static extern Vector64<long> AddSaturateScalar(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturateScalar_v64u64_v64u64")]
        public static extern Vector64<ulong> AddSaturateScalar(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddScalar_v64f64_v64f64")]
        public static extern Vector64<double> AddScalar(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddScalar_v64i64_v64i64")]
        public static extern Vector64<long> AddScalar(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddScalar_v64f32_v64f32")]
        public static extern Vector64<float> AddScalar(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddScalar_v64u64_v64u64")]
        public static extern Vector64<ulong> AddScalar(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v128i16_v64i8")]
        public static extern Vector128<short> AddWideningLower(Vector128<short> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v128i32_v64i16")]
        public static extern Vector128<int> AddWideningLower(Vector128<int> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v128i64_v64i32")]
        public static extern Vector128<long> AddWideningLower(Vector128<long> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v128u16_v64u8")]
        public static extern Vector128<ushort> AddWideningLower(Vector128<ushort> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v128u32_v64u16")]
        public static extern Vector128<uint> AddWideningLower(Vector128<uint> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v128u64_v64u32")]
        public static extern Vector128<ulong> AddWideningLower(Vector128<ulong> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v64u8_v64u8")]
        public static extern Vector128<ushort> AddWideningLower(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v64i16_v64i16")]
        public static extern Vector128<int> AddWideningLower(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v64i32_v64i32")]
        public static extern Vector128<long> AddWideningLower(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v64i8_v64i8")]
        public static extern Vector128<short> AddWideningLower(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v64u16_v64u16")]
        public static extern Vector128<uint> AddWideningLower(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningLower_v64u32_v64u32")]
        public static extern Vector128<ulong> AddWideningLower(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128u8_v128u8")]
        public static extern Vector128<ushort> AddWideningUpper(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128i16_v128i16")]
        public static extern Vector128<int> AddWideningUpper(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128i16_v128i8")]
        public static extern Vector128<short> AddWideningUpper(Vector128<short> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128i32_v128i16")]
        public static extern Vector128<int> AddWideningUpper(Vector128<int> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128i32_v128i32")]
        public static extern Vector128<long> AddWideningUpper(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128i64_v128i32")]
        public static extern Vector128<long> AddWideningUpper(Vector128<long> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128i8_v128i8")]
        public static extern Vector128<short> AddWideningUpper(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128u16_v128u8")]
        public static extern Vector128<ushort> AddWideningUpper(Vector128<ushort> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128u16_v128u16")]
        public static extern Vector128<uint> AddWideningUpper(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128u32_v128u16")]
        public static extern Vector128<uint> AddWideningUpper(Vector128<uint> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128u32_v128u32")]
        public static extern Vector128<ulong> AddWideningUpper(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddWideningUpper_v128u64_v128u32")]
        public static extern Vector128<ulong> AddWideningUpper(Vector128<ulong> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64u8_v64u8")]
        public static extern Vector64<byte> And(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64f64_v64f64")]
        public static extern Vector64<double> And(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64i16_v64i16")]
        public static extern Vector64<short> And(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64i32_v64i32")]
        public static extern Vector64<int> And(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64i64_v64i64")]
        public static extern Vector64<long> And(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64i8_v64i8")]
        public static extern Vector64<sbyte> And(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64f32_v64f32")]
        public static extern Vector64<float> And(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64u16_v64u16")]
        public static extern Vector64<ushort> And(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64u32_v64u32")]
        public static extern Vector64<uint> And(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v64u64_v64u64")]
        public static extern Vector64<ulong> And(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64u8_v64u8")]
        public static extern Vector64<byte> BitwiseClear(Vector64<byte> value, Vector64<byte> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64f64_v64f64")]
        public static extern Vector64<double> BitwiseClear(Vector64<double> value, Vector64<double> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64i16_v64i16")]
        public static extern Vector64<short> BitwiseClear(Vector64<short> value, Vector64<short> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64i32_v64i32")]
        public static extern Vector64<int> BitwiseClear(Vector64<int> value, Vector64<int> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64i64_v64i64")]
        public static extern Vector64<long> BitwiseClear(Vector64<long> value, Vector64<long> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64i8_v64i8")]
        public static extern Vector64<sbyte> BitwiseClear(Vector64<sbyte> value, Vector64<sbyte> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64f32_v64f32")]
        public static extern Vector64<float> BitwiseClear(Vector64<float> value, Vector64<float> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64u16_v64u16")]
        public static extern Vector64<ushort> BitwiseClear(Vector64<ushort> value, Vector64<ushort> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64u32_v64u32")]
        public static extern Vector64<uint> BitwiseClear(Vector64<uint> value, Vector64<uint> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v64u64_v64u64")]
        public static extern Vector64<ulong> BitwiseClear(Vector64<ulong> value, Vector64<ulong> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64u8_v64u8_v64u8")]
        public static extern Vector64<byte> BitwiseSelect(Vector64<byte> select, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64f64_v64f64_v64f64")]
        public static extern Vector64<double> BitwiseSelect(Vector64<double> select, Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> BitwiseSelect(Vector64<short> select, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> BitwiseSelect(Vector64<int> select, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64i64_v64i64_v64i64")]
        public static extern Vector64<long> BitwiseSelect(Vector64<long> select, Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64i8_v64i8_v64i8")]
        public static extern Vector64<sbyte> BitwiseSelect(Vector64<sbyte> select, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> BitwiseSelect(Vector64<float> select, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> BitwiseSelect(Vector64<ushort> select, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64u32_v64u32_v64u32")]
        public static extern Vector64<uint> BitwiseSelect(Vector64<uint> select, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v64u64_v64u64_v64u64")]
        public static extern Vector64<ulong> BitwiseSelect(Vector64<ulong> select, Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Ceiling_v64f32")]
        public static extern Vector64<float> Ceiling(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_CeilingScalar_v64f64")]
        public static extern Vector64<double> CeilingScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_CeilingScalar_v64f32")]
        public static extern Vector64<float> CeilingScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v64u8_v64u8")]
        public static extern Vector64<byte> CompareEqual(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v64i16_v64i16")]
        public static extern Vector64<short> CompareEqual(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v64i32_v64i32")]
        public static extern Vector64<int> CompareEqual(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v64i8_v64i8")]
        public static extern Vector64<sbyte> CompareEqual(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v64f32_v64f32")]
        public static extern Vector64<float> CompareEqual(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v64u32_v64u32")]
        public static extern Vector64<uint> CompareEqual(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v64u8_v64u8")]
        public static extern Vector64<byte> CompareGreaterThan(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v64i16_v64i16")]
        public static extern Vector64<short> CompareGreaterThan(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v64i32_v64i32")]
        public static extern Vector64<int> CompareGreaterThan(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v64i8_v64i8")]
        public static extern Vector64<sbyte> CompareGreaterThan(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v64f32_v64f32")]
        public static extern Vector64<float> CompareGreaterThan(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareGreaterThan(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v64u32_v64u32")]
        public static extern Vector64<uint> CompareGreaterThan(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v64u8_v64u8")]
        public static extern Vector64<byte> CompareGreaterThanOrEqual(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v64i16_v64i16")]
        public static extern Vector64<short> CompareGreaterThanOrEqual(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v64i32_v64i32")]
        public static extern Vector64<int> CompareGreaterThanOrEqual(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v64i8_v64i8")]
        public static extern Vector64<sbyte> CompareGreaterThanOrEqual(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v64f32_v64f32")]
        public static extern Vector64<float> CompareGreaterThanOrEqual(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareGreaterThanOrEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v64u32_v64u32")]
        public static extern Vector64<uint> CompareGreaterThanOrEqual(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v64u8_v64u8")]
        public static extern Vector64<byte> CompareLessThan(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v64i16_v64i16")]
        public static extern Vector64<short> CompareLessThan(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v64i32_v64i32")]
        public static extern Vector64<int> CompareLessThan(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v64i8_v64i8")]
        public static extern Vector64<sbyte> CompareLessThan(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v64f32_v64f32")]
        public static extern Vector64<float> CompareLessThan(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareLessThan(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v64u32_v64u32")]
        public static extern Vector64<uint> CompareLessThan(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v64u8_v64u8")]
        public static extern Vector64<byte> CompareLessThanOrEqual(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v64i16_v64i16")]
        public static extern Vector64<short> CompareLessThanOrEqual(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v64i32_v64i32")]
        public static extern Vector64<int> CompareLessThanOrEqual(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v64i8_v64i8")]
        public static extern Vector64<sbyte> CompareLessThanOrEqual(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v64f32_v64f32")]
        public static extern Vector64<float> CompareLessThanOrEqual(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareLessThanOrEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v64u32_v64u32")]
        public static extern Vector64<uint> CompareLessThanOrEqual(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v128f32_v128f32")]
        public static extern Vector128<float> CompareTest(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v64u8_v64u8")]
        public static extern Vector64<byte> CompareTest(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v64i16_v64i16")]
        public static extern Vector64<short> CompareTest(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v64i32_v64i32")]
        public static extern Vector64<int> CompareTest(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v64i8_v64i8")]
        public static extern Vector64<sbyte> CompareTest(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v64f32_v64f32")]
        public static extern Vector64<float> CompareTest(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareTest(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v64u32_v64u32")]
        public static extern Vector64<uint> CompareTest(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundAwayFromZero_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundAwayFromZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundAwayFromZeroScalar_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundAwayFromZeroScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToEven_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToEven(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToEvenScalar_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToEvenScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToNegativeInfinity_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToNegativeInfinity(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToNegativeInfinityScalar_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToNegativeInfinityScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToPositiveInfinity_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToPositiveInfinity(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToPositiveInfinityScalar_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToPositiveInfinityScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToZero_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToZeroScalar_v64f32")]
        public static extern Vector64<int> ConvertToInt32RoundToZeroScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToSingle_v64i32")]
        public static extern Vector64<float> ConvertToSingle(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToSingle_v64u32")]
        public static extern Vector64<float> ConvertToSingle(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToSingleScalar_v64i32")]
        public static extern Vector64<float> ConvertToSingleScalar(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToSingleScalar_v64u32")]
        public static extern Vector64<float> ConvertToSingleScalar(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundAwayFromZero_v128f32")]
        public static extern Vector128<uint> ConvertToUInt32RoundAwayFromZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundAwayFromZero_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundAwayFromZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundAwayFromZeroScalar_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundAwayFromZeroScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToEven_v128f32")]
        public static extern Vector128<uint> ConvertToUInt32RoundToEven(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToEven_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToEven(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToEvenScalar_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToEvenScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToNegativeInfinity_v128f32")]
        public static extern Vector128<uint> ConvertToUInt32RoundToNegativeInfinity(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToNegativeInfinity_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToNegativeInfinity(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToNegativeInfinityScalar_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToNegativeInfinityScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToPositiveInfinity_v128f32")]
        public static extern Vector128<uint> ConvertToUInt32RoundToPositiveInfinity(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToPositiveInfinity_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToPositiveInfinity(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToPositiveInfinityScalar_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToPositiveInfinityScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToZero_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToZeroScalar_v64f32")]
        public static extern Vector64<uint> ConvertToUInt32RoundToZeroScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_DivideScalar_v64f64_v64f64")]
        public static extern Vector64<double> DivideScalar(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_DivideScalar_v64f32_v64f32")]
        public static extern Vector64<float> DivideScalar(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v128u8_u8")]
        public static extern Vector128<byte> DuplicateSelectedScalarToVector128(Vector128<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v128i16_u8")]
        public static extern Vector128<short> DuplicateSelectedScalarToVector128(Vector128<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v128i32_u8")]
        public static extern Vector128<int> DuplicateSelectedScalarToVector128(Vector128<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v128i8_u8")]
        public static extern Vector128<sbyte> DuplicateSelectedScalarToVector128(Vector128<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v128f32_u8")]
        public static extern Vector128<float> DuplicateSelectedScalarToVector128(Vector128<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v128u16_u8")]
        public static extern Vector128<ushort> DuplicateSelectedScalarToVector128(Vector128<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v128u32_u8")]
        public static extern Vector128<uint> DuplicateSelectedScalarToVector128(Vector128<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v64u8_u8")]
        public static extern Vector128<byte> DuplicateSelectedScalarToVector128(Vector64<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v64i16_u8")]
        public static extern Vector128<short> DuplicateSelectedScalarToVector128(Vector64<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v64i32_u8")]
        public static extern Vector128<int> DuplicateSelectedScalarToVector128(Vector64<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v64i8_u8")]
        public static extern Vector128<sbyte> DuplicateSelectedScalarToVector128(Vector64<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v64f32_u8")]
        public static extern Vector128<float> DuplicateSelectedScalarToVector128(Vector64<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v64u16_u8")]
        public static extern Vector128<ushort> DuplicateSelectedScalarToVector128(Vector64<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector128_v64u32_u8")]
        public static extern Vector128<uint> DuplicateSelectedScalarToVector128(Vector64<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v128u8_u8")]
        public static extern Vector64<byte> DuplicateSelectedScalarToVector64(Vector128<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v128i16_u8")]
        public static extern Vector64<short> DuplicateSelectedScalarToVector64(Vector128<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v128i32_u8")]
        public static extern Vector64<int> DuplicateSelectedScalarToVector64(Vector128<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v128i8_u8")]
        public static extern Vector64<sbyte> DuplicateSelectedScalarToVector64(Vector128<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v128f32_u8")]
        public static extern Vector64<float> DuplicateSelectedScalarToVector64(Vector128<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v128u16_u8")]
        public static extern Vector64<ushort> DuplicateSelectedScalarToVector64(Vector128<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v128u32_u8")]
        public static extern Vector64<uint> DuplicateSelectedScalarToVector64(Vector128<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v64u8_u8")]
        public static extern Vector64<byte> DuplicateSelectedScalarToVector64(Vector64<byte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v64i16_u8")]
        public static extern Vector64<short> DuplicateSelectedScalarToVector64(Vector64<short> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v64i32_u8")]
        public static extern Vector64<int> DuplicateSelectedScalarToVector64(Vector64<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v64i8_u8")]
        public static extern Vector64<sbyte> DuplicateSelectedScalarToVector64(Vector64<sbyte> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v64f32_u8")]
        public static extern Vector64<float> DuplicateSelectedScalarToVector64(Vector64<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v64u16_u8")]
        public static extern Vector64<ushort> DuplicateSelectedScalarToVector64(Vector64<ushort> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateSelectedScalarToVector64_v64u32_u8")]
        public static extern Vector64<uint> DuplicateSelectedScalarToVector64(Vector64<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector64_u8")]
        public static extern Vector64<byte> DuplicateToVector64(byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector64_i16")]
        public static extern Vector64<short> DuplicateToVector64(short value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector64_i32")]
        public static extern Vector64<int> DuplicateToVector64(int value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector64_i8")]
        public static extern Vector64<sbyte> DuplicateToVector64(sbyte value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector64_f32")]
        public static extern Vector64<float> DuplicateToVector64(float value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector64_u16")]
        public static extern Vector64<ushort> DuplicateToVector64(ushort value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector64_u32")]
        public static extern Vector64<uint> DuplicateToVector64(uint value);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v64u8_u8")]
        public static extern byte Extract(Vector64<byte> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v64i16_u8")]
        public static extern short Extract(Vector64<short> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v64i32_u8")]
        public static extern int Extract(Vector64<int> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v64i8_u8")]
        public static extern sbyte Extract(Vector64<sbyte> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v64f32_u8")]
        public static extern float Extract(Vector64<float> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v64u16_u8")]
        public static extern ushort Extract(Vector64<ushort> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v64u32_u8")]
        public static extern uint Extract(Vector64<uint> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingLower_v128i16")]
        public static extern Vector64<sbyte> ExtractNarrowingLower(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingLower_v128i32")]
        public static extern Vector64<short> ExtractNarrowingLower(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingLower_v128i64")]
        public static extern Vector64<int> ExtractNarrowingLower(Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingLower_v128u16")]
        public static extern Vector64<byte> ExtractNarrowingLower(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingLower_v128u32")]
        public static extern Vector64<ushort> ExtractNarrowingLower(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingLower_v128u64")]
        public static extern Vector64<uint> ExtractNarrowingLower(Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateLower_v128i16")]
        public static extern Vector64<sbyte> ExtractNarrowingSaturateLower(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateLower_v128i32")]
        public static extern Vector64<short> ExtractNarrowingSaturateLower(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateLower_v128i64")]
        public static extern Vector64<int> ExtractNarrowingSaturateLower(Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateLower_v128u16")]
        public static extern Vector64<byte> ExtractNarrowingSaturateLower(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateLower_v128u32")]
        public static extern Vector64<ushort> ExtractNarrowingSaturateLower(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateLower_v128u64")]
        public static extern Vector64<uint> ExtractNarrowingSaturateLower(Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUnsignedLower_v128i16")]
        public static extern Vector64<byte> ExtractNarrowingSaturateUnsignedLower(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUnsignedLower_v128i32")]
        public static extern Vector64<ushort> ExtractNarrowingSaturateUnsignedLower(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUnsignedLower_v128i64")]
        public static extern Vector64<uint> ExtractNarrowingSaturateUnsignedLower(Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUnsignedUpper_v64u8_v128i16")]
        public static extern Vector128<byte> ExtractNarrowingSaturateUnsignedUpper(Vector64<byte> lower, Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUnsignedUpper_v64u16_v128i32")]
        public static extern Vector128<ushort> ExtractNarrowingSaturateUnsignedUpper(Vector64<ushort> lower, Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUnsignedUpper_v64u32_v128i64")]
        public static extern Vector128<uint> ExtractNarrowingSaturateUnsignedUpper(Vector64<uint> lower, Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUpper_v64u8_v128u16")]
        public static extern Vector128<byte> ExtractNarrowingSaturateUpper(Vector64<byte> lower, Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUpper_v64i16_v128i32")]
        public static extern Vector128<short> ExtractNarrowingSaturateUpper(Vector64<short> lower, Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUpper_v64i32_v128i64")]
        public static extern Vector128<int> ExtractNarrowingSaturateUpper(Vector64<int> lower, Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUpper_v64i8_v128i16")]
        public static extern Vector128<sbyte> ExtractNarrowingSaturateUpper(Vector64<sbyte> lower, Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUpper_v64u16_v128u32")]
        public static extern Vector128<ushort> ExtractNarrowingSaturateUpper(Vector64<ushort> lower, Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingSaturateUpper_v64u32_v128u64")]
        public static extern Vector128<uint> ExtractNarrowingSaturateUpper(Vector64<uint> lower, Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingUpper_v64u8_v128u16")]
        public static extern Vector128<byte> ExtractNarrowingUpper(Vector64<byte> lower, Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingUpper_v64i16_v128i32")]
        public static extern Vector128<short> ExtractNarrowingUpper(Vector64<short> lower, Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingUpper_v64i32_v128i64")]
        public static extern Vector128<int> ExtractNarrowingUpper(Vector64<int> lower, Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingUpper_v64i8_v128i16")]
        public static extern Vector128<sbyte> ExtractNarrowingUpper(Vector64<sbyte> lower, Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingUpper_v64u16_v128u32")]
        public static extern Vector128<ushort> ExtractNarrowingUpper(Vector64<ushort> lower, Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractNarrowingUpper_v64u32_v128u64")]
        public static extern Vector128<uint> ExtractNarrowingUpper(Vector64<uint> lower, Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector64_v64u8_v64u8_u8")]
        public static extern Vector64<byte> ExtractVector64(Vector64<byte> upper, Vector64<byte> lower, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector64_v64i16_v64i16_u8")]
        public static extern Vector64<short> ExtractVector64(Vector64<short> upper, Vector64<short> lower, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector64_v64i32_v64i32_u8")]
        public static extern Vector64<int> ExtractVector64(Vector64<int> upper, Vector64<int> lower, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector64_v64i8_v64i8_u8")]
        public static extern Vector64<sbyte> ExtractVector64(Vector64<sbyte> upper, Vector64<sbyte> lower, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector64_v64f32_v64f32_u8")]
        public static extern Vector64<float> ExtractVector64(Vector64<float> upper, Vector64<float> lower, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector64_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> ExtractVector64(Vector64<ushort> upper, Vector64<ushort> lower, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector64_v64u32_v64u32_u8")]
        public static extern Vector64<uint> ExtractVector64(Vector64<uint> upper, Vector64<uint> lower, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Floor_v64f32")]
        public static extern Vector64<float> Floor(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_FloorScalar_v64f64")]
        public static extern Vector64<double> FloorScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_FloorScalar_v64f32")]
        public static extern Vector64<float> FloorScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v128u8_v128u8")]
        public static extern Vector128<byte> FusedAddHalving(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v128i16_v128i16")]
        public static extern Vector128<short> FusedAddHalving(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v128i32_v128i32")]
        public static extern Vector128<int> FusedAddHalving(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v128i8_v128i8")]
        public static extern Vector128<sbyte> FusedAddHalving(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v128u16_v128u16")]
        public static extern Vector128<ushort> FusedAddHalving(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v128u32_v128u32")]
        public static extern Vector128<uint> FusedAddHalving(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v64u8_v64u8")]
        public static extern Vector64<byte> FusedAddHalving(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v64i16_v64i16")]
        public static extern Vector64<short> FusedAddHalving(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v64i32_v64i32")]
        public static extern Vector64<int> FusedAddHalving(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v64i8_v64i8")]
        public static extern Vector64<sbyte> FusedAddHalving(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v64u16_v64u16")]
        public static extern Vector64<ushort> FusedAddHalving(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddHalving_v64u32_v64u32")]
        public static extern Vector64<uint> FusedAddHalving(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v128u8_v128u8")]
        public static extern Vector128<byte> FusedAddRoundedHalving(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v128i16_v128i16")]
        public static extern Vector128<short> FusedAddRoundedHalving(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v128i32_v128i32")]
        public static extern Vector128<int> FusedAddRoundedHalving(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v128i8_v128i8")]
        public static extern Vector128<sbyte> FusedAddRoundedHalving(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v128u16_v128u16")]
        public static extern Vector128<ushort> FusedAddRoundedHalving(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v128u32_v128u32")]
        public static extern Vector128<uint> FusedAddRoundedHalving(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v64u8_v64u8")]
        public static extern Vector64<byte> FusedAddRoundedHalving(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v64i16_v64i16")]
        public static extern Vector64<short> FusedAddRoundedHalving(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v64i32_v64i32")]
        public static extern Vector64<int> FusedAddRoundedHalving(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v64i8_v64i8")]
        public static extern Vector64<sbyte> FusedAddRoundedHalving(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v64u16_v64u16")]
        public static extern Vector64<ushort> FusedAddRoundedHalving(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedAddRoundedHalving_v64u32_v64u32")]
        public static extern Vector64<uint> FusedAddRoundedHalving(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplyAdd_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> FusedMultiplyAdd(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplyAddNegatedScalar_v64f64_v64f64_v64f64")]
        public static extern Vector64<double> FusedMultiplyAddNegatedScalar(Vector64<double> addend, Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplyAddNegatedScalar_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> FusedMultiplyAddNegatedScalar(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplyAddScalar_v64f64_v64f64_v64f64")]
        public static extern Vector64<double> FusedMultiplyAddScalar(Vector64<double> addend, Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplyAddScalar_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> FusedMultiplyAddScalar(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplySubtract_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> FusedMultiplySubtract(Vector64<float> minuend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplySubtractNegatedScalar_v64f64_v64f64_v64f64")]
        public static extern Vector64<double> FusedMultiplySubtractNegatedScalar(Vector64<double> minuend, Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplySubtractNegatedScalar_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> FusedMultiplySubtractNegatedScalar(Vector64<float> minuend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplySubtractScalar_v64f64_v64f64_v64f64")]
        public static extern Vector64<double> FusedMultiplySubtractScalar(Vector64<double> minuend, Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplySubtractScalar_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> FusedMultiplySubtractScalar(Vector64<float> minuend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v128u8_v128u8")]
        public static extern Vector128<byte> FusedSubtractHalving(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v128i16_v128i16")]
        public static extern Vector128<short> FusedSubtractHalving(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v128i32_v128i32")]
        public static extern Vector128<int> FusedSubtractHalving(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v128i8_v128i8")]
        public static extern Vector128<sbyte> FusedSubtractHalving(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v128u16_v128u16")]
        public static extern Vector128<ushort> FusedSubtractHalving(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v128u32_v128u32")]
        public static extern Vector128<uint> FusedSubtractHalving(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v64u8_v64u8")]
        public static extern Vector64<byte> FusedSubtractHalving(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v64i16_v64i16")]
        public static extern Vector64<short> FusedSubtractHalving(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v64i32_v64i32")]
        public static extern Vector64<int> FusedSubtractHalving(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v64i8_v64i8")]
        public static extern Vector64<sbyte> FusedSubtractHalving(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v64u16_v64u16")]
        public static extern Vector64<ushort> FusedSubtractHalving(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedSubtractHalving_v64u32_v64u32")]
        public static extern Vector64<uint> FusedSubtractHalving(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v64u8_u8_u8")]
        public static extern Vector64<byte> Insert(Vector64<byte> vector, [ConstantExpected] byte index, byte data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v64i16_u8_i16")]
        public static extern Vector64<short> Insert(Vector64<short> vector, [ConstantExpected] byte index, short data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v64i32_u8_i32")]
        public static extern Vector64<int> Insert(Vector64<int> vector, [ConstantExpected] byte index, int data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v64i8_u8_i8")]
        public static extern Vector64<sbyte> Insert(Vector64<sbyte> vector, [ConstantExpected] byte index, sbyte data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v64f32_u8_f32")]
        public static extern Vector64<float> Insert(Vector64<float> vector, [ConstantExpected] byte index, float data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v64u16_u8_u16")]
        public static extern Vector64<ushort> Insert(Vector64<ushort> vector, [ConstantExpected] byte index, ushort data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v64u32_u8_u32")]
        public static extern Vector64<uint> Insert(Vector64<uint> vector, [ConstantExpected] byte index, uint data);

        [CS2X.Native("cs2x_arm_AdvSimd_InsertScalar_v128f64_u8_v64f64")]
        public static extern Vector128<double> InsertScalar(Vector128<double> result, [ConstantExpected] byte resultIndex, Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_InsertScalar_v128i64_u8_v64i64")]
        public static extern Vector128<long> InsertScalar(Vector128<long> result, [ConstantExpected] byte resultIndex, Vector64<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_InsertScalar_v128u64_u8_v64u64")]
        public static extern Vector128<ulong> InsertScalar(Vector128<ulong> result, [ConstantExpected] byte resultIndex, Vector64<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingSignCount_v64i16")]
        public static extern Vector64<short> LeadingSignCount(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingSignCount_v64i32")]
        public static extern Vector64<int> LeadingSignCount(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingSignCount_v64i8")]
        public static extern Vector64<sbyte> LeadingSignCount(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v64u8")]
        public static extern Vector64<byte> LeadingZeroCount(Vector64<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v64i16")]
        public static extern Vector64<short> LeadingZeroCount(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v64i32")]
        public static extern Vector64<int> LeadingZeroCount(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v64i8")]
        public static extern Vector64<sbyte> LeadingZeroCount(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v64u16")]
        public static extern Vector64<ushort> LeadingZeroCount(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v64u32")]
        public static extern Vector64<uint> LeadingZeroCount(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v64u8_v64u8")]
        public static extern Vector64<byte> Max(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v64i16_v64i16")]
        public static extern Vector64<short> Max(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v64i32_v64i32")]
        public static extern Vector64<int> Max(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v64i8_v64i8")]
        public static extern Vector64<sbyte> Max(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v64f32_v64f32")]
        public static extern Vector64<float> Max(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v64u16_v64u16")]
        public static extern Vector64<ushort> Max(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v64u32_v64u32")]
        public static extern Vector64<uint> Max(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxNumber_v64f32_v64f32")]
        public static extern Vector64<float> MaxNumber(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxNumberScalar_v64f64_v64f64")]
        public static extern Vector64<double> MaxNumberScalar(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxNumberScalar_v64f32_v64f32")]
        public static extern Vector64<float> MaxNumberScalar(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxPairwise_v64u8_v64u8")]
        public static extern Vector64<byte> MaxPairwise(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxPairwise_v64i16_v64i16")]
        public static extern Vector64<short> MaxPairwise(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxPairwise_v64i32_v64i32")]
        public static extern Vector64<int> MaxPairwise(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxPairwise_v64i8_v64i8")]
        public static extern Vector64<sbyte> MaxPairwise(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxPairwise_v64f32_v64f32")]
        public static extern Vector64<float> MaxPairwise(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> MaxPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxPairwise_v64u32_v64u32")]
        public static extern Vector64<uint> MaxPairwise(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v64u8_v64u8")]
        public static extern Vector64<byte> Min(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v64i16_v64i16")]
        public static extern Vector64<short> Min(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v64i32_v64i32")]
        public static extern Vector64<int> Min(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v64i8_v64i8")]
        public static extern Vector64<sbyte> Min(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v64f32_v64f32")]
        public static extern Vector64<float> Min(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v64u16_v64u16")]
        public static extern Vector64<ushort> Min(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v64u32_v64u32")]
        public static extern Vector64<uint> Min(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinNumber_v64f32_v64f32")]
        public static extern Vector64<float> MinNumber(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinNumberScalar_v64f64_v64f64")]
        public static extern Vector64<double> MinNumberScalar(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinNumberScalar_v64f32_v64f32")]
        public static extern Vector64<float> MinNumberScalar(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinPairwise_v64u8_v64u8")]
        public static extern Vector64<byte> MinPairwise(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinPairwise_v64i16_v64i16")]
        public static extern Vector64<short> MinPairwise(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinPairwise_v64i32_v64i32")]
        public static extern Vector64<int> MinPairwise(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinPairwise_v64i8_v64i8")]
        public static extern Vector64<sbyte> MinPairwise(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinPairwise_v64f32_v64f32")]
        public static extern Vector64<float> MinPairwise(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> MinPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinPairwise_v64u32_v64u32")]
        public static extern Vector64<uint> MinPairwise(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v64u8_v64u8")]
        public static extern Vector64<byte> Multiply(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v64i16_v64i16")]
        public static extern Vector64<short> Multiply(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v64i32_v64i32")]
        public static extern Vector64<int> Multiply(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v64i8_v64i8")]
        public static extern Vector64<sbyte> Multiply(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v64f32_v64f32")]
        public static extern Vector64<float> Multiply(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v64u16_v64u16")]
        public static extern Vector64<ushort> Multiply(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v64u32_v64u32")]
        public static extern Vector64<uint> Multiply(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v64u8_v64u8_v64u8")]
        public static extern Vector64<byte> MultiplyAdd(Vector64<byte> addend, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyAdd(Vector64<short> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyAdd(Vector64<int> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v64i8_v64i8_v64i8")]
        public static extern Vector64<sbyte> MultiplyAdd(Vector64<sbyte> addend, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> MultiplyAdd(Vector64<ushort> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v64u32_v64u32_v64u32")]
        public static extern Vector64<uint> MultiplyAdd(Vector64<uint> addend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v128i16_v128i16_v64i16")]
        public static extern Vector128<short> MultiplyAddByScalar(Vector128<short> addend, Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v128i32_v128i32_v64i32")]
        public static extern Vector128<int> MultiplyAddByScalar(Vector128<int> addend, Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v128u16_v128u16_v64u16")]
        public static extern Vector128<ushort> MultiplyAddByScalar(Vector128<ushort> addend, Vector128<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v128u32_v128u32_v64u32")]
        public static extern Vector128<uint> MultiplyAddByScalar(Vector128<uint> addend, Vector128<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyAddByScalar(Vector64<short> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyAddByScalar(Vector64<int> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> MultiplyAddByScalar(Vector64<ushort> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddByScalar_v64u32_v64u32_v64u32")]
        public static extern Vector64<uint> MultiplyAddByScalar(Vector64<uint> addend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128i16_v128i16_v128i16_u8")]
        public static extern Vector128<short> MultiplyAddBySelectedScalar(Vector128<short> addend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128i16_v128i16_v64i16_u8")]
        public static extern Vector128<short> MultiplyAddBySelectedScalar(Vector128<short> addend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128i32_v128i32_v128i32_u8")]
        public static extern Vector128<int> MultiplyAddBySelectedScalar(Vector128<int> addend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128i32_v128i32_v64i32_u8")]
        public static extern Vector128<int> MultiplyAddBySelectedScalar(Vector128<int> addend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128u16_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> MultiplyAddBySelectedScalar(Vector128<ushort> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128u16_v128u16_v64u16_u8")]
        public static extern Vector128<ushort> MultiplyAddBySelectedScalar(Vector128<ushort> addend, Vector128<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128u32_v128u32_v128u32_u8")]
        public static extern Vector128<uint> MultiplyAddBySelectedScalar(Vector128<uint> addend, Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v128u32_v128u32_v64u32_u8")]
        public static extern Vector128<uint> MultiplyAddBySelectedScalar(Vector128<uint> addend, Vector128<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64i16_v64i16_v128i16_u8")]
        public static extern Vector64<short> MultiplyAddBySelectedScalar(Vector64<short> addend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64i16_v64i16_v64i16_u8")]
        public static extern Vector64<short> MultiplyAddBySelectedScalar(Vector64<short> addend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64i32_v64i32_v128i32_u8")]
        public static extern Vector64<int> MultiplyAddBySelectedScalar(Vector64<int> addend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64i32_v64i32_v64i32_u8")]
        public static extern Vector64<int> MultiplyAddBySelectedScalar(Vector64<int> addend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64u16_v64u16_v128u16_u8")]
        public static extern Vector64<ushort> MultiplyAddBySelectedScalar(Vector64<ushort> addend, Vector64<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64u16_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> MultiplyAddBySelectedScalar(Vector64<ushort> addend, Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64u32_v64u32_v128u32_u8")]
        public static extern Vector64<uint> MultiplyAddBySelectedScalar(Vector64<uint> addend, Vector64<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAddBySelectedScalar_v64u32_v64u32_v64u32_u8")]
        public static extern Vector64<uint> MultiplyAddBySelectedScalar(Vector64<uint> addend, Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v128i16_v64i16")]
        public static extern Vector128<short> MultiplyByScalar(Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v128i32_v64i32")]
        public static extern Vector128<int> MultiplyByScalar(Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v128f32_v64f32")]
        public static extern Vector128<float> MultiplyByScalar(Vector128<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v128u16_v64u16")]
        public static extern Vector128<ushort> MultiplyByScalar(Vector128<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v128u32_v64u32")]
        public static extern Vector128<uint> MultiplyByScalar(Vector128<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyByScalar(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyByScalar(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v64f32_v64f32")]
        public static extern Vector64<float> MultiplyByScalar(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v64u16_v64u16")]
        public static extern Vector64<ushort> MultiplyByScalar(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyByScalar_v64u32_v64u32")]
        public static extern Vector64<uint> MultiplyByScalar(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128i16_v128i16_u8")]
        public static extern Vector128<short> MultiplyBySelectedScalar(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128i16_v64i16_u8")]
        public static extern Vector128<short> MultiplyBySelectedScalar(Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128i32_v128i32_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalar(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128i32_v64i32_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalar(Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128f32_v128f32_u8")]
        public static extern Vector128<float> MultiplyBySelectedScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128f32_v64f32_u8")]
        public static extern Vector128<float> MultiplyBySelectedScalar(Vector128<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> MultiplyBySelectedScalar(Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128u16_v64u16_u8")]
        public static extern Vector128<ushort> MultiplyBySelectedScalar(Vector128<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128u32_v128u32_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalar(Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v128u32_v64u32_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalar(Vector128<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64i16_v128i16_u8")]
        public static extern Vector64<short> MultiplyBySelectedScalar(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64i16_v64i16_u8")]
        public static extern Vector64<short> MultiplyBySelectedScalar(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64i32_v128i32_u8")]
        public static extern Vector64<int> MultiplyBySelectedScalar(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64i32_v64i32_u8")]
        public static extern Vector64<int> MultiplyBySelectedScalar(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64f32_v128f32_u8")]
        public static extern Vector64<float> MultiplyBySelectedScalar(Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64f32_v64f32_u8")]
        public static extern Vector64<float> MultiplyBySelectedScalar(Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64u16_v128u16_u8")]
        public static extern Vector64<ushort> MultiplyBySelectedScalar(Vector64<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> MultiplyBySelectedScalar(Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64u32_v128u32_u8")]
        public static extern Vector64<uint> MultiplyBySelectedScalar(Vector64<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalar_v64u32_v64u32_u8")]
        public static extern Vector64<uint> MultiplyBySelectedScalar(Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningLower(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningLower(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningLower(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningLower(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64u16_v128u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningLower(Vector64<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64u16_v64u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningLower(Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64u32_v128u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningLower(Vector64<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLower_v64u32_v64u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningLower(Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128i32_v64i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<int> addend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128i32_v64i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<int> addend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128i64_v64i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<long> addend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128i64_v64i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<long> addend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128u32_v64u16_v128u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<uint> addend, Vector64<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128u32_v64u16_v64u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<uint> addend, Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128u64_v64u32_v128u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<ulong> addend, Vector64<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndAdd_v128u64_v64u32_v64u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningLowerAndAdd(Vector128<ulong> addend, Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128i32_v64i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<int> minuend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128i32_v64i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<int> minuend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128i64_v64i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<long> minuend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128i64_v64i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<long> minuend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128u32_v64u16_v128u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<uint> minuend, Vector64<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128u32_v64u16_v64u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<uint> minuend, Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128u64_v64u32_v128u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<ulong> minuend, Vector64<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningLowerAndSubtract_v128u64_v64u32_v64u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningLowerAndSubtract(Vector128<ulong> minuend, Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningUpper(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningUpper(Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningUpper(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningUpper(Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128u16_v128u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningUpper(Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128u16_v64u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningUpper(Vector128<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128u32_v128u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningUpper(Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpper_v128u32_v64u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningUpper(Vector128<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128i32_v128i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<int> addend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128i32_v128i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<int> addend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128i64_v128i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<long> addend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128i64_v128i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<long> addend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128u32_v128u16_v128u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<uint> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128u32_v128u16_v64u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<uint> addend, Vector128<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128u64_v128u32_v128u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<ulong> addend, Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndAdd_v128u64_v128u32_v64u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningUpperAndAdd(Vector128<ulong> addend, Vector128<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128i32_v128i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<int> minuend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128i32_v128i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<int> minuend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128i64_v128i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<long> minuend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128i64_v128i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<long> minuend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128u32_v128u16_v128u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<uint> minuend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128u32_v128u16_v64u16_u8")]
        public static extern Vector128<uint> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<uint> minuend, Vector128<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128u64_v128u32_v128u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<ulong> minuend, Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyBySelectedScalarWideningUpperAndSubtract_v128u64_v128u32_v64u32_u8")]
        public static extern Vector128<ulong> MultiplyBySelectedScalarWideningUpperAndSubtract(Vector128<ulong> minuend, Vector128<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingByScalarSaturateHigh_v128i16_v64i16")]
        public static extern Vector128<short> MultiplyDoublingByScalarSaturateHigh(Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingByScalarSaturateHigh_v128i32_v64i32")]
        public static extern Vector128<int> MultiplyDoublingByScalarSaturateHigh(Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingByScalarSaturateHigh_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyDoublingByScalarSaturateHigh(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingByScalarSaturateHigh_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyDoublingByScalarSaturateHigh(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v128i16_v128i16_u8")]
        public static extern Vector128<short> MultiplyDoublingBySelectedScalarSaturateHigh(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v128i16_v64i16_u8")]
        public static extern Vector128<short> MultiplyDoublingBySelectedScalarSaturateHigh(Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v128i32_v128i32_u8")]
        public static extern Vector128<int> MultiplyDoublingBySelectedScalarSaturateHigh(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v128i32_v64i32_u8")]
        public static extern Vector128<int> MultiplyDoublingBySelectedScalarSaturateHigh(Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v64i16_v128i16_u8")]
        public static extern Vector64<short> MultiplyDoublingBySelectedScalarSaturateHigh(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v64i16_v64i16_u8")]
        public static extern Vector64<short> MultiplyDoublingBySelectedScalarSaturateHigh(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v64i32_v128i32_u8")]
        public static extern Vector64<int> MultiplyDoublingBySelectedScalarSaturateHigh(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingBySelectedScalarSaturateHigh_v64i32_v64i32_u8")]
        public static extern Vector64<int> MultiplyDoublingBySelectedScalarSaturateHigh(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingSaturateHigh_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyDoublingSaturateHigh(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingSaturateHigh_v128i32_v128i32")]
        public static extern Vector128<int> MultiplyDoublingSaturateHigh(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingSaturateHigh_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyDoublingSaturateHigh(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingSaturateHigh_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyDoublingSaturateHigh(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerAndAddSaturate_v128i32_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerAndAddSaturate(Vector128<int> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerAndAddSaturate_v128i64_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerAndAddSaturate(Vector128<long> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerAndSubtractSaturate_v128i32_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerAndSubtractSaturate(Vector128<int> minuend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerAndSubtractSaturate_v128i64_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerAndSubtractSaturate(Vector128<long> minuend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerByScalarAndAddSaturate_v128i32_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerByScalarAndAddSaturate(Vector128<int> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerByScalarAndAddSaturate_v128i64_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerByScalarAndAddSaturate(Vector128<long> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerByScalarAndSubtractSaturate_v128i32_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerByScalarAndSubtractSaturate(Vector128<int> minuend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerByScalarAndSubtractSaturate_v128i64_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerByScalarAndSubtractSaturate(Vector128<long> minuend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate_v128i32_v64i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate(Vector128<int> addend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate_v128i32_v64i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate(Vector128<int> addend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate_v128i64_v64i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate(Vector128<long> addend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate_v128i64_v64i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate(Vector128<long> addend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate_v128i32_v64i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate(Vector128<int> minuend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate_v128i32_v64i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate(Vector128<int> minuend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate_v128i64_v64i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate(Vector128<long> minuend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate_v128i64_v64i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate(Vector128<long> minuend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLower_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateLower(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLower_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateLower(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLowerByScalar_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateLowerByScalar(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLowerByScalar_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateLowerByScalar(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLowerBySelectedScalar_v64i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateLowerBySelectedScalar(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLowerBySelectedScalar_v64i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateLowerBySelectedScalar(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLowerBySelectedScalar_v64i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateLowerBySelectedScalar(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateLowerBySelectedScalar_v64i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateLowerBySelectedScalar(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpper_v128i16_v128i16")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateUpper(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpper_v128i32_v128i32")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateUpper(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpperByScalar_v128i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateUpperByScalar(Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpperByScalar_v128i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateUpperByScalar(Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpperBySelectedScalar_v128i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateUpperBySelectedScalar(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpperBySelectedScalar_v128i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningSaturateUpperBySelectedScalar(Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpperBySelectedScalar_v128i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateUpperBySelectedScalar(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningSaturateUpperBySelectedScalar_v128i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningSaturateUpperBySelectedScalar(Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperAndAddSaturate_v128i32_v128i16_v128i16")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperAndAddSaturate(Vector128<int> addend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperAndAddSaturate_v128i64_v128i32_v128i32")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperAndAddSaturate(Vector128<long> addend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperAndSubtractSaturate_v128i32_v128i16_v128i16")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperAndSubtractSaturate(Vector128<int> minuend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperAndSubtractSaturate_v128i64_v128i32_v128i32")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperAndSubtractSaturate(Vector128<long> minuend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperByScalarAndAddSaturate_v128i32_v128i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperByScalarAndAddSaturate(Vector128<int> addend, Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperByScalarAndAddSaturate_v128i64_v128i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperByScalarAndAddSaturate(Vector128<long> addend, Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperByScalarAndSubtractSaturate_v128i32_v128i16_v64i16")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperByScalarAndSubtractSaturate(Vector128<int> minuend, Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperByScalarAndSubtractSaturate_v128i64_v128i32_v64i32")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperByScalarAndSubtractSaturate(Vector128<long> minuend, Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate_v128i32_v128i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate(Vector128<int> addend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate_v128i32_v128i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate(Vector128<int> addend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate_v128i64_v128i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate(Vector128<long> addend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate_v128i64_v128i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate(Vector128<long> addend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate_v128i32_v128i16_v128i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate(Vector128<int> minuend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate_v128i32_v128i16_v64i16_u8")]
        public static extern Vector128<int> MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate(Vector128<int> minuend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate_v128i64_v128i32_v128i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate(Vector128<long> minuend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate_v128i64_v128i32_v64i32_u8")]
        public static extern Vector128<long> MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate(Vector128<long> minuend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingByScalarSaturateHigh_v128i16_v64i16")]
        public static extern Vector128<short> MultiplyRoundedDoublingByScalarSaturateHigh(Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingByScalarSaturateHigh_v128i32_v64i32")]
        public static extern Vector128<int> MultiplyRoundedDoublingByScalarSaturateHigh(Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingByScalarSaturateHigh_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyRoundedDoublingByScalarSaturateHigh(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingByScalarSaturateHigh_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyRoundedDoublingByScalarSaturateHigh(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v128i16_v128i16_u8")]
        public static extern Vector128<short> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v128i16_v64i16_u8")]
        public static extern Vector128<short> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v128i32_v128i32_u8")]
        public static extern Vector128<int> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v128i32_v64i32_u8")]
        public static extern Vector128<int> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v64i16_v128i16_u8")]
        public static extern Vector64<short> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v64i16_v64i16_u8")]
        public static extern Vector64<short> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v64i32_v128i32_u8")]
        public static extern Vector64<int> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingBySelectedScalarSaturateHigh_v64i32_v64i32_u8")]
        public static extern Vector64<int> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingSaturateHigh_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyRoundedDoublingSaturateHigh(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingSaturateHigh_v128i32_v128i32")]
        public static extern Vector128<int> MultiplyRoundedDoublingSaturateHigh(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingSaturateHigh_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyRoundedDoublingSaturateHigh(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyRoundedDoublingSaturateHigh_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyRoundedDoublingSaturateHigh(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyScalar_v64f64_v64f64")]
        public static extern Vector64<double> MultiplyScalar(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyScalar_v64f32_v64f32")]
        public static extern Vector64<float> MultiplyScalar(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyScalarBySelectedScalar_v64f32_v128f32_u8")]
        public static extern Vector64<float> MultiplyScalarBySelectedScalar(Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyScalarBySelectedScalar_v64f32_v64f32_u8")]
        public static extern Vector64<float> MultiplyScalarBySelectedScalar(Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v64u8_v64u8_v64u8")]
        public static extern Vector64<byte> MultiplySubtract(Vector64<byte> minuend, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> MultiplySubtract(Vector64<short> minuend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> MultiplySubtract(Vector64<int> minuend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v64i8_v64i8_v64i8")]
        public static extern Vector64<sbyte> MultiplySubtract(Vector64<sbyte> minuend, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> MultiplySubtract(Vector64<ushort> minuend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v64u32_v64u32_v64u32")]
        public static extern Vector64<uint> MultiplySubtract(Vector64<uint> minuend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v128i16_v128i16_v64i16")]
        public static extern Vector128<short> MultiplySubtractByScalar(Vector128<short> minuend, Vector128<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v128i32_v128i32_v64i32")]
        public static extern Vector128<int> MultiplySubtractByScalar(Vector128<int> minuend, Vector128<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v128u16_v128u16_v64u16")]
        public static extern Vector128<ushort> MultiplySubtractByScalar(Vector128<ushort> minuend, Vector128<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v128u32_v128u32_v64u32")]
        public static extern Vector128<uint> MultiplySubtractByScalar(Vector128<uint> minuend, Vector128<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> MultiplySubtractByScalar(Vector64<short> minuend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> MultiplySubtractByScalar(Vector64<int> minuend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> MultiplySubtractByScalar(Vector64<ushort> minuend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractByScalar_v64u32_v64u32_v64u32")]
        public static extern Vector64<uint> MultiplySubtractByScalar(Vector64<uint> minuend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128i16_v128i16_v128i16_u8")]
        public static extern Vector128<short> MultiplySubtractBySelectedScalar(Vector128<short> minuend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128i16_v128i16_v64i16_u8")]
        public static extern Vector128<short> MultiplySubtractBySelectedScalar(Vector128<short> minuend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128i32_v128i32_v128i32_u8")]
        public static extern Vector128<int> MultiplySubtractBySelectedScalar(Vector128<int> minuend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128i32_v128i32_v64i32_u8")]
        public static extern Vector128<int> MultiplySubtractBySelectedScalar(Vector128<int> minuend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128u16_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> MultiplySubtractBySelectedScalar(Vector128<ushort> minuend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128u16_v128u16_v64u16_u8")]
        public static extern Vector128<ushort> MultiplySubtractBySelectedScalar(Vector128<ushort> minuend, Vector128<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128u32_v128u32_v128u32_u8")]
        public static extern Vector128<uint> MultiplySubtractBySelectedScalar(Vector128<uint> minuend, Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v128u32_v128u32_v64u32_u8")]
        public static extern Vector128<uint> MultiplySubtractBySelectedScalar(Vector128<uint> minuend, Vector128<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64i16_v64i16_v128i16_u8")]
        public static extern Vector64<short> MultiplySubtractBySelectedScalar(Vector64<short> minuend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64i16_v64i16_v64i16_u8")]
        public static extern Vector64<short> MultiplySubtractBySelectedScalar(Vector64<short> minuend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64i32_v64i32_v128i32_u8")]
        public static extern Vector64<int> MultiplySubtractBySelectedScalar(Vector64<int> minuend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64i32_v64i32_v64i32_u8")]
        public static extern Vector64<int> MultiplySubtractBySelectedScalar(Vector64<int> minuend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64u16_v64u16_v128u16_u8")]
        public static extern Vector64<ushort> MultiplySubtractBySelectedScalar(Vector64<ushort> minuend, Vector64<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64u16_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> MultiplySubtractBySelectedScalar(Vector64<ushort> minuend, Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64u32_v64u32_v128u32_u8")]
        public static extern Vector64<uint> MultiplySubtractBySelectedScalar(Vector64<uint> minuend, Vector64<uint> left, Vector128<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtractBySelectedScalar_v64u32_v64u32_v64u32_u8")]
        public static extern Vector64<uint> MultiplySubtractBySelectedScalar(Vector64<uint> minuend, Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLower_v64u8_v64u8")]
        public static extern Vector128<ushort> MultiplyWideningLower(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLower_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyWideningLower(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLower_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyWideningLower(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLower_v64i8_v64i8")]
        public static extern Vector128<short> MultiplyWideningLower(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLower_v64u16_v64u16")]
        public static extern Vector128<uint> MultiplyWideningLower(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLower_v64u32_v64u32")]
        public static extern Vector128<ulong> MultiplyWideningLower(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndAdd_v128i16_v64i8_v64i8")]
        public static extern Vector128<short> MultiplyWideningLowerAndAdd(Vector128<short> addend, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndAdd_v128i32_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyWideningLowerAndAdd(Vector128<int> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndAdd_v128i64_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyWideningLowerAndAdd(Vector128<long> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndAdd_v128u16_v64u8_v64u8")]
        public static extern Vector128<ushort> MultiplyWideningLowerAndAdd(Vector128<ushort> addend, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndAdd_v128u32_v64u16_v64u16")]
        public static extern Vector128<uint> MultiplyWideningLowerAndAdd(Vector128<uint> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndAdd_v128u64_v64u32_v64u32")]
        public static extern Vector128<ulong> MultiplyWideningLowerAndAdd(Vector128<ulong> addend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndSubtract_v128i16_v64i8_v64i8")]
        public static extern Vector128<short> MultiplyWideningLowerAndSubtract(Vector128<short> minuend, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndSubtract_v128i32_v64i16_v64i16")]
        public static extern Vector128<int> MultiplyWideningLowerAndSubtract(Vector128<int> minuend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndSubtract_v128i64_v64i32_v64i32")]
        public static extern Vector128<long> MultiplyWideningLowerAndSubtract(Vector128<long> minuend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndSubtract_v128u16_v64u8_v64u8")]
        public static extern Vector128<ushort> MultiplyWideningLowerAndSubtract(Vector128<ushort> minuend, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndSubtract_v128u32_v64u16_v64u16")]
        public static extern Vector128<uint> MultiplyWideningLowerAndSubtract(Vector128<uint> minuend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningLowerAndSubtract_v128u64_v64u32_v64u32")]
        public static extern Vector128<ulong> MultiplyWideningLowerAndSubtract(Vector128<ulong> minuend, Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpper_v128u8_v128u8")]
        public static extern Vector128<ushort> MultiplyWideningUpper(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpper_v128i16_v128i16")]
        public static extern Vector128<int> MultiplyWideningUpper(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpper_v128i32_v128i32")]
        public static extern Vector128<long> MultiplyWideningUpper(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpper_v128i8_v128i8")]
        public static extern Vector128<short> MultiplyWideningUpper(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpper_v128u16_v128u16")]
        public static extern Vector128<uint> MultiplyWideningUpper(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpper_v128u32_v128u32")]
        public static extern Vector128<ulong> MultiplyWideningUpper(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndAdd_v128i16_v128i8_v128i8")]
        public static extern Vector128<short> MultiplyWideningUpperAndAdd(Vector128<short> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndAdd_v128i32_v128i16_v128i16")]
        public static extern Vector128<int> MultiplyWideningUpperAndAdd(Vector128<int> addend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndAdd_v128i64_v128i32_v128i32")]
        public static extern Vector128<long> MultiplyWideningUpperAndAdd(Vector128<long> addend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndAdd_v128u16_v128u8_v128u8")]
        public static extern Vector128<ushort> MultiplyWideningUpperAndAdd(Vector128<ushort> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndAdd_v128u32_v128u16_v128u16")]
        public static extern Vector128<uint> MultiplyWideningUpperAndAdd(Vector128<uint> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndAdd_v128u64_v128u32_v128u32")]
        public static extern Vector128<ulong> MultiplyWideningUpperAndAdd(Vector128<ulong> addend, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndSubtract_v128i16_v128i8_v128i8")]
        public static extern Vector128<short> MultiplyWideningUpperAndSubtract(Vector128<short> minuend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndSubtract_v128i32_v128i16_v128i16")]
        public static extern Vector128<int> MultiplyWideningUpperAndSubtract(Vector128<int> minuend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndSubtract_v128i64_v128i32_v128i32")]
        public static extern Vector128<long> MultiplyWideningUpperAndSubtract(Vector128<long> minuend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndSubtract_v128u16_v128u8_v128u8")]
        public static extern Vector128<ushort> MultiplyWideningUpperAndSubtract(Vector128<ushort> minuend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndSubtract_v128u32_v128u16_v128u16")]
        public static extern Vector128<uint> MultiplyWideningUpperAndSubtract(Vector128<uint> minuend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyWideningUpperAndSubtract_v128u64_v128u32_v128u32")]
        public static extern Vector128<ulong> MultiplyWideningUpperAndSubtract(Vector128<ulong> minuend, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v64i16")]
        public static extern Vector64<short> Negate(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v64i32")]
        public static extern Vector64<int> Negate(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v64i8")]
        public static extern Vector64<sbyte> Negate(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v64f32")]
        public static extern Vector64<float> Negate(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateSaturate_v128i16")]
        public static extern Vector128<short> NegateSaturate(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateSaturate_v128i32")]
        public static extern Vector128<int> NegateSaturate(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateSaturate_v128i8")]
        public static extern Vector128<sbyte> NegateSaturate(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateSaturate_v64i16")]
        public static extern Vector64<short> NegateSaturate(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateSaturate_v64i32")]
        public static extern Vector64<int> NegateSaturate(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateSaturate_v64i8")]
        public static extern Vector64<sbyte> NegateSaturate(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateScalar_v64f64")]
        public static extern Vector64<double> NegateScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_NegateScalar_v64f32")]
        public static extern Vector64<float> NegateScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64u8")]
        public static extern Vector64<byte> Not(Vector64<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64f64")]
        public static extern Vector64<double> Not(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64i16")]
        public static extern Vector64<short> Not(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64i32")]
        public static extern Vector64<int> Not(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64i64")]
        public static extern Vector64<long> Not(Vector64<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64i8")]
        public static extern Vector64<sbyte> Not(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64f32")]
        public static extern Vector64<float> Not(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64u16")]
        public static extern Vector64<ushort> Not(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64u32")]
        public static extern Vector64<uint> Not(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v64u64")]
        public static extern Vector64<ulong> Not(Vector64<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64u8_v64u8")]
        public static extern Vector64<byte> Or(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64f64_v64f64")]
        public static extern Vector64<double> Or(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64i16_v64i16")]
        public static extern Vector64<short> Or(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64i32_v64i32")]
        public static extern Vector64<int> Or(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64i64_v64i64")]
        public static extern Vector64<long> Or(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64i8_v64i8")]
        public static extern Vector64<sbyte> Or(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64f32_v64f32")]
        public static extern Vector64<float> Or(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64u16_v64u16")]
        public static extern Vector64<ushort> Or(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64u32_v64u32")]
        public static extern Vector64<uint> Or(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v64u64_v64u64")]
        public static extern Vector64<ulong> Or(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64u8_v64u8")]
        public static extern Vector64<byte> OrNot(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64f64_v64f64")]
        public static extern Vector64<double> OrNot(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64i16_v64i16")]
        public static extern Vector64<short> OrNot(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64i32_v64i32")]
        public static extern Vector64<int> OrNot(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64i64_v64i64")]
        public static extern Vector64<long> OrNot(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64i8_v64i8")]
        public static extern Vector64<sbyte> OrNot(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64f32_v64f32")]
        public static extern Vector64<float> OrNot(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64u16_v64u16")]
        public static extern Vector64<ushort> OrNot(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64u32_v64u32")]
        public static extern Vector64<uint> OrNot(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v64u64_v64u64")]
        public static extern Vector64<ulong> OrNot(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiply_v128u8_v128u8")]
        public static extern Vector128<byte> PolynomialMultiply(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiply_v128i8_v128i8")]
        public static extern Vector128<sbyte> PolynomialMultiply(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiply_v64u8_v64u8")]
        public static extern Vector64<byte> PolynomialMultiply(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiply_v64i8_v64i8")]
        public static extern Vector64<sbyte> PolynomialMultiply(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiplyWideningLower_v64u8_v64u8")]
        public static extern Vector128<ushort> PolynomialMultiplyWideningLower(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiplyWideningLower_v64i8_v64i8")]
        public static extern Vector128<short> PolynomialMultiplyWideningLower(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiplyWideningUpper_v128u8_v128u8")]
        public static extern Vector128<ushort> PolynomialMultiplyWideningUpper(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PolynomialMultiplyWideningUpper_v128i8_v128i8")]
        public static extern Vector128<short> PolynomialMultiplyWideningUpper(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_PopCount_v64u8")]
        public static extern Vector64<byte> PopCount(Vector64<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_PopCount_v64i8")]
        public static extern Vector64<sbyte> PopCount(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalEstimate_v64f32")]
        public static extern Vector64<float> ReciprocalEstimate(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalEstimate_v64u32")]
        public static extern Vector64<uint> ReciprocalEstimate(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalSquareRootEstimate_v64f32")]
        public static extern Vector64<float> ReciprocalSquareRootEstimate(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalSquareRootEstimate_v64u32")]
        public static extern Vector64<uint> ReciprocalSquareRootEstimate(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalSquareRootStep_v64f32_v64f32")]
        public static extern Vector64<float> ReciprocalSquareRootStep(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalStep_v64f32_v64f32")]
        public static extern Vector64<float> ReciprocalStep(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v64i32")]
        public static extern Vector64<int> ReverseElement16(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v64i64")]
        public static extern Vector64<long> ReverseElement16(Vector64<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v64u32")]
        public static extern Vector64<uint> ReverseElement16(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v64u64")]
        public static extern Vector64<ulong> ReverseElement16(Vector64<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement32_v64i64")]
        public static extern Vector64<long> ReverseElement32(Vector64<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement32_v64u64")]
        public static extern Vector64<ulong> ReverseElement32(Vector64<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v64i16")]
        public static extern Vector64<short> ReverseElement8(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v64i32")]
        public static extern Vector64<int> ReverseElement8(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v64i64")]
        public static extern Vector64<long> ReverseElement8(Vector64<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v64u16")]
        public static extern Vector64<ushort> ReverseElement8(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v64u32")]
        public static extern Vector64<uint> ReverseElement8(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v64u64")]
        public static extern Vector64<ulong> ReverseElement8(Vector64<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundAwayFromZero_v64f32")]
        public static extern Vector64<float> RoundAwayFromZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundAwayFromZeroScalar_v64f64")]
        public static extern Vector64<double> RoundAwayFromZeroScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundAwayFromZeroScalar_v64f32")]
        public static extern Vector64<float> RoundAwayFromZeroScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNearest_v64f32")]
        public static extern Vector64<float> RoundToNearest(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNearestScalar_v64f64")]
        public static extern Vector64<double> RoundToNearestScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNearestScalar_v64f32")]
        public static extern Vector64<float> RoundToNearestScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNegativeInfinity_v64f32")]
        public static extern Vector64<float> RoundToNegativeInfinity(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNegativeInfinityScalar_v64f64")]
        public static extern Vector64<double> RoundToNegativeInfinityScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNegativeInfinityScalar_v64f32")]
        public static extern Vector64<float> RoundToNegativeInfinityScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToPositiveInfinity_v64f32")]
        public static extern Vector64<float> RoundToPositiveInfinity(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToPositiveInfinityScalar_v64f64")]
        public static extern Vector64<double> RoundToPositiveInfinityScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToPositiveInfinityScalar_v64f32")]
        public static extern Vector64<float> RoundToPositiveInfinityScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToZero_v64f32")]
        public static extern Vector64<float> RoundToZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToZeroScalar_v64f64")]
        public static extern Vector64<double> RoundToZeroScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToZeroScalar_v64f32")]
        public static extern Vector64<float> RoundToZeroScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmetic_v64i16_v64i16")]
        public static extern Vector64<short> ShiftArithmetic(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmetic_v64i32_v64i32")]
        public static extern Vector64<int> ShiftArithmetic(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmetic_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftArithmetic(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRounded_v128i16_v128i16")]
        public static extern Vector128<short> ShiftArithmeticRounded(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRounded_v128i32_v128i32")]
        public static extern Vector128<int> ShiftArithmeticRounded(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRounded_v128i64_v128i64")]
        public static extern Vector128<long> ShiftArithmeticRounded(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRounded_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftArithmeticRounded(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRounded_v64i16_v64i16")]
        public static extern Vector64<short> ShiftArithmeticRounded(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRounded_v64i32_v64i32")]
        public static extern Vector64<int> ShiftArithmeticRounded(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRounded_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftArithmeticRounded(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturate_v128i16_v128i16")]
        public static extern Vector128<short> ShiftArithmeticRoundedSaturate(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturate_v128i32_v128i32")]
        public static extern Vector128<int> ShiftArithmeticRoundedSaturate(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturate_v128i64_v128i64")]
        public static extern Vector128<long> ShiftArithmeticRoundedSaturate(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftArithmeticRoundedSaturate(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturate_v64i16_v64i16")]
        public static extern Vector64<short> ShiftArithmeticRoundedSaturate(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturate_v64i32_v64i32")]
        public static extern Vector64<int> ShiftArithmeticRoundedSaturate(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturate_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftArithmeticRoundedSaturate(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedSaturateScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftArithmeticRoundedSaturateScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticRoundedScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftArithmeticRoundedScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturate_v128i16_v128i16")]
        public static extern Vector128<short> ShiftArithmeticSaturate(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturate_v128i32_v128i32")]
        public static extern Vector128<int> ShiftArithmeticSaturate(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturate_v128i64_v128i64")]
        public static extern Vector128<long> ShiftArithmeticSaturate(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftArithmeticSaturate(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturate_v64i16_v64i16")]
        public static extern Vector64<short> ShiftArithmeticSaturate(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturate_v64i32_v64i32")]
        public static extern Vector64<int> ShiftArithmeticSaturate(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturate_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftArithmeticSaturate(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticSaturateScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftArithmeticSaturateScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmeticScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftArithmeticScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128u8_v128u8_u8")]
        public static extern Vector128<byte> ShiftLeftAndInsert(Vector128<byte> left, Vector128<byte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128i16_v128i16_u8")]
        public static extern Vector128<short> ShiftLeftAndInsert(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128i32_v128i32_u8")]
        public static extern Vector128<int> ShiftLeftAndInsert(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128i64_v128i64_u8")]
        public static extern Vector128<long> ShiftLeftAndInsert(Vector128<long> left, Vector128<long> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftLeftAndInsert(Vector128<sbyte> left, Vector128<sbyte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> ShiftLeftAndInsert(Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128u32_v128u32_u8")]
        public static extern Vector128<uint> ShiftLeftAndInsert(Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> ShiftLeftAndInsert(Vector128<ulong> left, Vector128<ulong> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v64u8_v64u8_u8")]
        public static extern Vector64<byte> ShiftLeftAndInsert(Vector64<byte> left, Vector64<byte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v64i16_v64i16_u8")]
        public static extern Vector64<short> ShiftLeftAndInsert(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v64i32_v64i32_u8")]
        public static extern Vector64<int> ShiftLeftAndInsert(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v64i8_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftLeftAndInsert(Vector64<sbyte> left, Vector64<sbyte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> ShiftLeftAndInsert(Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsert_v64u32_v64u32_u8")]
        public static extern Vector64<uint> ShiftLeftAndInsert(Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsertScalar_v64i64_v64i64_u8")]
        public static extern Vector64<long> ShiftLeftAndInsertScalar(Vector64<long> left, Vector64<long> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftAndInsertScalar_v64u64_v64u64_u8")]
        public static extern Vector64<ulong> ShiftLeftAndInsertScalar(Vector64<ulong> left, Vector64<ulong> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v64u8_u8")]
        public static extern Vector64<byte> ShiftLeftLogical(Vector64<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v64i16_u8")]
        public static extern Vector64<short> ShiftLeftLogical(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v64i32_u8")]
        public static extern Vector64<int> ShiftLeftLogical(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftLeftLogical(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v64u16_u8")]
        public static extern Vector64<ushort> ShiftLeftLogical(Vector64<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v64u32_u8")]
        public static extern Vector64<uint> ShiftLeftLogical(Vector64<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128u8_u8")]
        public static extern Vector128<byte> ShiftLeftLogicalSaturate(Vector128<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128i16_u8")]
        public static extern Vector128<short> ShiftLeftLogicalSaturate(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128i32_u8")]
        public static extern Vector128<int> ShiftLeftLogicalSaturate(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128i64_u8")]
        public static extern Vector128<long> ShiftLeftLogicalSaturate(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftLeftLogicalSaturate(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128u16_u8")]
        public static extern Vector128<ushort> ShiftLeftLogicalSaturate(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128u32_u8")]
        public static extern Vector128<uint> ShiftLeftLogicalSaturate(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v128u64_u8")]
        public static extern Vector128<ulong> ShiftLeftLogicalSaturate(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v64u8_u8")]
        public static extern Vector64<byte> ShiftLeftLogicalSaturate(Vector64<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v64i16_u8")]
        public static extern Vector64<short> ShiftLeftLogicalSaturate(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v64i32_u8")]
        public static extern Vector64<int> ShiftLeftLogicalSaturate(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftLeftLogicalSaturate(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v64u16_u8")]
        public static extern Vector64<ushort> ShiftLeftLogicalSaturate(Vector64<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturate_v64u32_u8")]
        public static extern Vector64<uint> ShiftLeftLogicalSaturate(Vector64<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateScalar_v64i64_u8")]
        public static extern Vector64<long> ShiftLeftLogicalSaturateScalar(Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateScalar_v64u64_u8")]
        public static extern Vector64<ulong> ShiftLeftLogicalSaturateScalar(Vector64<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsigned_v128i16_u8")]
        public static extern Vector128<ushort> ShiftLeftLogicalSaturateUnsigned(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsigned_v128i32_u8")]
        public static extern Vector128<uint> ShiftLeftLogicalSaturateUnsigned(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsigned_v128i64_u8")]
        public static extern Vector128<ulong> ShiftLeftLogicalSaturateUnsigned(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsigned_v128i8_u8")]
        public static extern Vector128<byte> ShiftLeftLogicalSaturateUnsigned(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsigned_v64i16_u8")]
        public static extern Vector64<ushort> ShiftLeftLogicalSaturateUnsigned(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsigned_v64i32_u8")]
        public static extern Vector64<uint> ShiftLeftLogicalSaturateUnsigned(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsigned_v64i8_u8")]
        public static extern Vector64<byte> ShiftLeftLogicalSaturateUnsigned(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalSaturateUnsignedScalar_v64i64_u8")]
        public static extern Vector64<ulong> ShiftLeftLogicalSaturateUnsignedScalar(Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalScalar_v64i64_u8")]
        public static extern Vector64<long> ShiftLeftLogicalScalar(Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalScalar_v64u64_u8")]
        public static extern Vector64<ulong> ShiftLeftLogicalScalar(Vector64<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningLower_v64u8_u8")]
        public static extern Vector128<ushort> ShiftLeftLogicalWideningLower(Vector64<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningLower_v64i16_u8")]
        public static extern Vector128<int> ShiftLeftLogicalWideningLower(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningLower_v64i32_u8")]
        public static extern Vector128<long> ShiftLeftLogicalWideningLower(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningLower_v64i8_u8")]
        public static extern Vector128<short> ShiftLeftLogicalWideningLower(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningLower_v64u16_u8")]
        public static extern Vector128<uint> ShiftLeftLogicalWideningLower(Vector64<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningLower_v64u32_u8")]
        public static extern Vector128<ulong> ShiftLeftLogicalWideningLower(Vector64<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningUpper_v128u8_u8")]
        public static extern Vector128<ushort> ShiftLeftLogicalWideningUpper(Vector128<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningUpper_v128i16_u8")]
        public static extern Vector128<int> ShiftLeftLogicalWideningUpper(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningUpper_v128i32_u8")]
        public static extern Vector128<long> ShiftLeftLogicalWideningUpper(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningUpper_v128i8_u8")]
        public static extern Vector128<short> ShiftLeftLogicalWideningUpper(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningUpper_v128u16_u8")]
        public static extern Vector128<uint> ShiftLeftLogicalWideningUpper(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogicalWideningUpper_v128u32_u8")]
        public static extern Vector128<ulong> ShiftLeftLogicalWideningUpper(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v64u8_v64i8")]
        public static extern Vector64<byte> ShiftLogical(Vector64<byte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v64i16_v64i16")]
        public static extern Vector64<short> ShiftLogical(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v64i32_v64i32")]
        public static extern Vector64<int> ShiftLogical(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftLogical(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v64u16_v64i16")]
        public static extern Vector64<ushort> ShiftLogical(Vector64<ushort> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v64u32_v64i32")]
        public static extern Vector64<uint> ShiftLogical(Vector64<uint> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128u8_v128i8")]
        public static extern Vector128<byte> ShiftLogicalRounded(Vector128<byte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128i16_v128i16")]
        public static extern Vector128<short> ShiftLogicalRounded(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128i32_v128i32")]
        public static extern Vector128<int> ShiftLogicalRounded(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128i64_v128i64")]
        public static extern Vector128<long> ShiftLogicalRounded(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftLogicalRounded(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128u16_v128i16")]
        public static extern Vector128<ushort> ShiftLogicalRounded(Vector128<ushort> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128u32_v128i32")]
        public static extern Vector128<uint> ShiftLogicalRounded(Vector128<uint> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v128u64_v128i64")]
        public static extern Vector128<ulong> ShiftLogicalRounded(Vector128<ulong> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v64u8_v64i8")]
        public static extern Vector64<byte> ShiftLogicalRounded(Vector64<byte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v64i16_v64i16")]
        public static extern Vector64<short> ShiftLogicalRounded(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v64i32_v64i32")]
        public static extern Vector64<int> ShiftLogicalRounded(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftLogicalRounded(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v64u16_v64i16")]
        public static extern Vector64<ushort> ShiftLogicalRounded(Vector64<ushort> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRounded_v64u32_v64i32")]
        public static extern Vector64<uint> ShiftLogicalRounded(Vector64<uint> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128u8_v128i8")]
        public static extern Vector128<byte> ShiftLogicalRoundedSaturate(Vector128<byte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128i16_v128i16")]
        public static extern Vector128<short> ShiftLogicalRoundedSaturate(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128i32_v128i32")]
        public static extern Vector128<int> ShiftLogicalRoundedSaturate(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128i64_v128i64")]
        public static extern Vector128<long> ShiftLogicalRoundedSaturate(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftLogicalRoundedSaturate(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128u16_v128i16")]
        public static extern Vector128<ushort> ShiftLogicalRoundedSaturate(Vector128<ushort> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128u32_v128i32")]
        public static extern Vector128<uint> ShiftLogicalRoundedSaturate(Vector128<uint> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v128u64_v128i64")]
        public static extern Vector128<ulong> ShiftLogicalRoundedSaturate(Vector128<ulong> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v64u8_v64i8")]
        public static extern Vector64<byte> ShiftLogicalRoundedSaturate(Vector64<byte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v64i16_v64i16")]
        public static extern Vector64<short> ShiftLogicalRoundedSaturate(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v64i32_v64i32")]
        public static extern Vector64<int> ShiftLogicalRoundedSaturate(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftLogicalRoundedSaturate(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v64u16_v64i16")]
        public static extern Vector64<ushort> ShiftLogicalRoundedSaturate(Vector64<ushort> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturate_v64u32_v64i32")]
        public static extern Vector64<uint> ShiftLogicalRoundedSaturate(Vector64<uint> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturateScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftLogicalRoundedSaturateScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedSaturateScalar_v64u64_v64i64")]
        public static extern Vector64<ulong> ShiftLogicalRoundedSaturateScalar(Vector64<ulong> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftLogicalRoundedScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalRoundedScalar_v64u64_v64i64")]
        public static extern Vector64<ulong> ShiftLogicalRoundedScalar(Vector64<ulong> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128u8_v128i8")]
        public static extern Vector128<byte> ShiftLogicalSaturate(Vector128<byte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128i16_v128i16")]
        public static extern Vector128<short> ShiftLogicalSaturate(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128i32_v128i32")]
        public static extern Vector128<int> ShiftLogicalSaturate(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128i64_v128i64")]
        public static extern Vector128<long> ShiftLogicalSaturate(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftLogicalSaturate(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128u16_v128i16")]
        public static extern Vector128<ushort> ShiftLogicalSaturate(Vector128<ushort> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128u32_v128i32")]
        public static extern Vector128<uint> ShiftLogicalSaturate(Vector128<uint> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v128u64_v128i64")]
        public static extern Vector128<ulong> ShiftLogicalSaturate(Vector128<ulong> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v64u8_v64i8")]
        public static extern Vector64<byte> ShiftLogicalSaturate(Vector64<byte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v64i16_v64i16")]
        public static extern Vector64<short> ShiftLogicalSaturate(Vector64<short> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v64i32_v64i32")]
        public static extern Vector64<int> ShiftLogicalSaturate(Vector64<int> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v64i8_v64i8")]
        public static extern Vector64<sbyte> ShiftLogicalSaturate(Vector64<sbyte> value, Vector64<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v64u16_v64i16")]
        public static extern Vector64<ushort> ShiftLogicalSaturate(Vector64<ushort> value, Vector64<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturate_v64u32_v64i32")]
        public static extern Vector64<uint> ShiftLogicalSaturate(Vector64<uint> value, Vector64<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturateScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftLogicalSaturateScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalSaturateScalar_v64u64_v64i64")]
        public static extern Vector64<ulong> ShiftLogicalSaturateScalar(Vector64<ulong> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalScalar_v64i64_v64i64")]
        public static extern Vector64<long> ShiftLogicalScalar(Vector64<long> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogicalScalar_v64u64_v64i64")]
        public static extern Vector64<ulong> ShiftLogicalScalar(Vector64<ulong> value, Vector64<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128u8_v128u8_u8")]
        public static extern Vector128<byte> ShiftRightAndInsert(Vector128<byte> left, Vector128<byte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128i16_v128i16_u8")]
        public static extern Vector128<short> ShiftRightAndInsert(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128i32_v128i32_u8")]
        public static extern Vector128<int> ShiftRightAndInsert(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128i64_v128i64_u8")]
        public static extern Vector128<long> ShiftRightAndInsert(Vector128<long> left, Vector128<long> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightAndInsert(Vector128<sbyte> left, Vector128<sbyte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> ShiftRightAndInsert(Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128u32_v128u32_u8")]
        public static extern Vector128<uint> ShiftRightAndInsert(Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> ShiftRightAndInsert(Vector128<ulong> left, Vector128<ulong> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v64u8_v64u8_u8")]
        public static extern Vector64<byte> ShiftRightAndInsert(Vector64<byte> left, Vector64<byte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v64i16_v64i16_u8")]
        public static extern Vector64<short> ShiftRightAndInsert(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v64i32_v64i32_u8")]
        public static extern Vector64<int> ShiftRightAndInsert(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v64i8_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightAndInsert(Vector64<sbyte> left, Vector64<sbyte> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> ShiftRightAndInsert(Vector64<ushort> left, Vector64<ushort> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsert_v64u32_v64u32_u8")]
        public static extern Vector64<uint> ShiftRightAndInsert(Vector64<uint> left, Vector64<uint> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsertScalar_v64i64_v64i64_u8")]
        public static extern Vector64<long> ShiftRightAndInsertScalar(Vector64<long> left, Vector64<long> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightAndInsertScalar_v64u64_v64u64_u8")]
        public static extern Vector64<ulong> ShiftRightAndInsertScalar(Vector64<ulong> left, Vector64<ulong> right, [ConstantExpected] byte shift);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmetic_v64i16_u8")]
        public static extern Vector64<short> ShiftRightArithmetic(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmetic_v64i32_u8")]
        public static extern Vector64<int> ShiftRightArithmetic(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmetic_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightArithmetic(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAdd_v128i16_v128i16_u8")]
        public static extern Vector128<short> ShiftRightArithmeticAdd(Vector128<short> addend, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAdd_v128i32_v128i32_u8")]
        public static extern Vector128<int> ShiftRightArithmeticAdd(Vector128<int> addend, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAdd_v128i64_v128i64_u8")]
        public static extern Vector128<long> ShiftRightArithmeticAdd(Vector128<long> addend, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAdd_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightArithmeticAdd(Vector128<sbyte> addend, Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAdd_v64i16_v64i16_u8")]
        public static extern Vector64<short> ShiftRightArithmeticAdd(Vector64<short> addend, Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAdd_v64i32_v64i32_u8")]
        public static extern Vector64<int> ShiftRightArithmeticAdd(Vector64<int> addend, Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAdd_v64i8_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightArithmeticAdd(Vector64<sbyte> addend, Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticAddScalar_v64i64_v64i64_u8")]
        public static extern Vector64<long> ShiftRightArithmeticAddScalar(Vector64<long> addend, Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateLower_v128i16_u8")]
        public static extern Vector64<sbyte> ShiftRightArithmeticNarrowingSaturateLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateLower_v128i32_u8")]
        public static extern Vector64<short> ShiftRightArithmeticNarrowingSaturateLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateLower_v128i64_u8")]
        public static extern Vector64<int> ShiftRightArithmeticNarrowingSaturateLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUnsignedLower_v128i16_u8")]
        public static extern Vector64<byte> ShiftRightArithmeticNarrowingSaturateUnsignedLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUnsignedLower_v128i32_u8")]
        public static extern Vector64<ushort> ShiftRightArithmeticNarrowingSaturateUnsignedLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUnsignedLower_v128i64_u8")]
        public static extern Vector64<uint> ShiftRightArithmeticNarrowingSaturateUnsignedLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUnsignedUpper_v64u8_v128i16_u8")]
        public static extern Vector128<byte> ShiftRightArithmeticNarrowingSaturateUnsignedUpper(Vector64<byte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUnsignedUpper_v64u16_v128i32_u8")]
        public static extern Vector128<ushort> ShiftRightArithmeticNarrowingSaturateUnsignedUpper(Vector64<ushort> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUnsignedUpper_v64u32_v128i64_u8")]
        public static extern Vector128<uint> ShiftRightArithmeticNarrowingSaturateUnsignedUpper(Vector64<uint> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUpper_v64i16_v128i32_u8")]
        public static extern Vector128<short> ShiftRightArithmeticNarrowingSaturateUpper(Vector64<short> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUpper_v64i32_v128i64_u8")]
        public static extern Vector128<int> ShiftRightArithmeticNarrowingSaturateUpper(Vector64<int> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticNarrowingSaturateUpper_v64i8_v128i16_u8")]
        public static extern Vector128<sbyte> ShiftRightArithmeticNarrowingSaturateUpper(Vector64<sbyte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRounded_v128i16_u8")]
        public static extern Vector128<short> ShiftRightArithmeticRounded(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRounded_v128i32_u8")]
        public static extern Vector128<int> ShiftRightArithmeticRounded(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRounded_v128i64_u8")]
        public static extern Vector128<long> ShiftRightArithmeticRounded(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRounded_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightArithmeticRounded(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRounded_v64i16_u8")]
        public static extern Vector64<short> ShiftRightArithmeticRounded(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRounded_v64i32_u8")]
        public static extern Vector64<int> ShiftRightArithmeticRounded(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRounded_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightArithmeticRounded(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAdd_v128i16_v128i16_u8")]
        public static extern Vector128<short> ShiftRightArithmeticRoundedAdd(Vector128<short> addend, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAdd_v128i32_v128i32_u8")]
        public static extern Vector128<int> ShiftRightArithmeticRoundedAdd(Vector128<int> addend, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAdd_v128i64_v128i64_u8")]
        public static extern Vector128<long> ShiftRightArithmeticRoundedAdd(Vector128<long> addend, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAdd_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightArithmeticRoundedAdd(Vector128<sbyte> addend, Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAdd_v64i16_v64i16_u8")]
        public static extern Vector64<short> ShiftRightArithmeticRoundedAdd(Vector64<short> addend, Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAdd_v64i32_v64i32_u8")]
        public static extern Vector64<int> ShiftRightArithmeticRoundedAdd(Vector64<int> addend, Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAdd_v64i8_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightArithmeticRoundedAdd(Vector64<sbyte> addend, Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedAddScalar_v64i64_v64i64_u8")]
        public static extern Vector64<long> ShiftRightArithmeticRoundedAddScalar(Vector64<long> addend, Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateLower_v128i16_u8")]
        public static extern Vector64<sbyte> ShiftRightArithmeticRoundedNarrowingSaturateLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateLower_v128i32_u8")]
        public static extern Vector64<short> ShiftRightArithmeticRoundedNarrowingSaturateLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateLower_v128i64_u8")]
        public static extern Vector64<int> ShiftRightArithmeticRoundedNarrowingSaturateLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedLower_v128i16_u8")]
        public static extern Vector64<byte> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedLower_v128i32_u8")]
        public static extern Vector64<ushort> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedLower_v128i64_u8")]
        public static extern Vector64<uint> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedUpper_v64u8_v128i16_u8")]
        public static extern Vector128<byte> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedUpper(Vector64<byte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedUpper_v64u16_v128i32_u8")]
        public static extern Vector128<ushort> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedUpper(Vector64<ushort> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedUpper_v64u32_v128i64_u8")]
        public static extern Vector128<uint> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedUpper(Vector64<uint> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUpper_v64i16_v128i32_u8")]
        public static extern Vector128<short> ShiftRightArithmeticRoundedNarrowingSaturateUpper(Vector64<short> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUpper_v64i32_v128i64_u8")]
        public static extern Vector128<int> ShiftRightArithmeticRoundedNarrowingSaturateUpper(Vector64<int> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedNarrowingSaturateUpper_v64i8_v128i16_u8")]
        public static extern Vector128<sbyte> ShiftRightArithmeticRoundedNarrowingSaturateUpper(Vector64<sbyte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticRoundedScalar_v64i64_u8")]
        public static extern Vector64<long> ShiftRightArithmeticRoundedScalar(Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmeticScalar_v64i64_u8")]
        public static extern Vector64<long> ShiftRightArithmeticScalar(Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v64u8_u8")]
        public static extern Vector64<byte> ShiftRightLogical(Vector64<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v64i16_u8")]
        public static extern Vector64<short> ShiftRightLogical(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v64i32_u8")]
        public static extern Vector64<int> ShiftRightLogical(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightLogical(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v64u16_u8")]
        public static extern Vector64<ushort> ShiftRightLogical(Vector64<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v64u32_u8")]
        public static extern Vector64<uint> ShiftRightLogical(Vector64<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128u8_v128u8_u8")]
        public static extern Vector128<byte> ShiftRightLogicalAdd(Vector128<byte> addend, Vector128<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128i16_v128i16_u8")]
        public static extern Vector128<short> ShiftRightLogicalAdd(Vector128<short> addend, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128i32_v128i32_u8")]
        public static extern Vector128<int> ShiftRightLogicalAdd(Vector128<int> addend, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128i64_v128i64_u8")]
        public static extern Vector128<long> ShiftRightLogicalAdd(Vector128<long> addend, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightLogicalAdd(Vector128<sbyte> addend, Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> ShiftRightLogicalAdd(Vector128<ushort> addend, Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128u32_v128u32_u8")]
        public static extern Vector128<uint> ShiftRightLogicalAdd(Vector128<uint> addend, Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> ShiftRightLogicalAdd(Vector128<ulong> addend, Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v64u8_v64u8_u8")]
        public static extern Vector64<byte> ShiftRightLogicalAdd(Vector64<byte> addend, Vector64<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v64i16_v64i16_u8")]
        public static extern Vector64<short> ShiftRightLogicalAdd(Vector64<short> addend, Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v64i32_v64i32_u8")]
        public static extern Vector64<int> ShiftRightLogicalAdd(Vector64<int> addend, Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v64i8_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightLogicalAdd(Vector64<sbyte> addend, Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> ShiftRightLogicalAdd(Vector64<ushort> addend, Vector64<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAdd_v64u32_v64u32_u8")]
        public static extern Vector64<uint> ShiftRightLogicalAdd(Vector64<uint> addend, Vector64<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAddScalar_v64i64_v64i64_u8")]
        public static extern Vector64<long> ShiftRightLogicalAddScalar(Vector64<long> addend, Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalAddScalar_v64u64_v64u64_u8")]
        public static extern Vector64<ulong> ShiftRightLogicalAddScalar(Vector64<ulong> addend, Vector64<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingLower_v128i16_u8")]
        public static extern Vector64<sbyte> ShiftRightLogicalNarrowingLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingLower_v128i32_u8")]
        public static extern Vector64<short> ShiftRightLogicalNarrowingLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingLower_v128i64_u8")]
        public static extern Vector64<int> ShiftRightLogicalNarrowingLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingLower_v128u16_u8")]
        public static extern Vector64<byte> ShiftRightLogicalNarrowingLower(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingLower_v128u32_u8")]
        public static extern Vector64<ushort> ShiftRightLogicalNarrowingLower(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingLower_v128u64_u8")]
        public static extern Vector64<uint> ShiftRightLogicalNarrowingLower(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateLower_v128i16_u8")]
        public static extern Vector64<sbyte> ShiftRightLogicalNarrowingSaturateLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateLower_v128i32_u8")]
        public static extern Vector64<short> ShiftRightLogicalNarrowingSaturateLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateLower_v128i64_u8")]
        public static extern Vector64<int> ShiftRightLogicalNarrowingSaturateLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateLower_v128u16_u8")]
        public static extern Vector64<byte> ShiftRightLogicalNarrowingSaturateLower(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateLower_v128u32_u8")]
        public static extern Vector64<ushort> ShiftRightLogicalNarrowingSaturateLower(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateLower_v128u64_u8")]
        public static extern Vector64<uint> ShiftRightLogicalNarrowingSaturateLower(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateUpper_v64u8_v128u16_u8")]
        public static extern Vector128<byte> ShiftRightLogicalNarrowingSaturateUpper(Vector64<byte> lower, Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateUpper_v64i16_v128i32_u8")]
        public static extern Vector128<short> ShiftRightLogicalNarrowingSaturateUpper(Vector64<short> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateUpper_v64i32_v128i64_u8")]
        public static extern Vector128<int> ShiftRightLogicalNarrowingSaturateUpper(Vector64<int> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateUpper_v64i8_v128i16_u8")]
        public static extern Vector128<sbyte> ShiftRightLogicalNarrowingSaturateUpper(Vector64<sbyte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateUpper_v64u16_v128u32_u8")]
        public static extern Vector128<ushort> ShiftRightLogicalNarrowingSaturateUpper(Vector64<ushort> lower, Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingSaturateUpper_v64u32_v128u64_u8")]
        public static extern Vector128<uint> ShiftRightLogicalNarrowingSaturateUpper(Vector64<uint> lower, Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingUpper_v64u8_v128u16_u8")]
        public static extern Vector128<byte> ShiftRightLogicalNarrowingUpper(Vector64<byte> lower, Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingUpper_v64i16_v128i32_u8")]
        public static extern Vector128<short> ShiftRightLogicalNarrowingUpper(Vector64<short> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingUpper_v64i32_v128i64_u8")]
        public static extern Vector128<int> ShiftRightLogicalNarrowingUpper(Vector64<int> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingUpper_v64i8_v128i16_u8")]
        public static extern Vector128<sbyte> ShiftRightLogicalNarrowingUpper(Vector64<sbyte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingUpper_v64u16_v128u32_u8")]
        public static extern Vector128<ushort> ShiftRightLogicalNarrowingUpper(Vector64<ushort> lower, Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalNarrowingUpper_v64u32_v128u64_u8")]
        public static extern Vector128<uint> ShiftRightLogicalNarrowingUpper(Vector64<uint> lower, Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128u8_u8")]
        public static extern Vector128<byte> ShiftRightLogicalRounded(Vector128<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128i16_u8")]
        public static extern Vector128<short> ShiftRightLogicalRounded(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128i32_u8")]
        public static extern Vector128<int> ShiftRightLogicalRounded(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128i64_u8")]
        public static extern Vector128<long> ShiftRightLogicalRounded(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightLogicalRounded(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128u16_u8")]
        public static extern Vector128<ushort> ShiftRightLogicalRounded(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128u32_u8")]
        public static extern Vector128<uint> ShiftRightLogicalRounded(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v128u64_u8")]
        public static extern Vector128<ulong> ShiftRightLogicalRounded(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v64u8_u8")]
        public static extern Vector64<byte> ShiftRightLogicalRounded(Vector64<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v64i16_u8")]
        public static extern Vector64<short> ShiftRightLogicalRounded(Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v64i32_u8")]
        public static extern Vector64<int> ShiftRightLogicalRounded(Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightLogicalRounded(Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v64u16_u8")]
        public static extern Vector64<ushort> ShiftRightLogicalRounded(Vector64<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRounded_v64u32_u8")]
        public static extern Vector64<uint> ShiftRightLogicalRounded(Vector64<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128u8_v128u8_u8")]
        public static extern Vector128<byte> ShiftRightLogicalRoundedAdd(Vector128<byte> addend, Vector128<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128i16_v128i16_u8")]
        public static extern Vector128<short> ShiftRightLogicalRoundedAdd(Vector128<short> addend, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128i32_v128i32_u8")]
        public static extern Vector128<int> ShiftRightLogicalRoundedAdd(Vector128<int> addend, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128i64_v128i64_u8")]
        public static extern Vector128<long> ShiftRightLogicalRoundedAdd(Vector128<long> addend, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightLogicalRoundedAdd(Vector128<sbyte> addend, Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> ShiftRightLogicalRoundedAdd(Vector128<ushort> addend, Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128u32_v128u32_u8")]
        public static extern Vector128<uint> ShiftRightLogicalRoundedAdd(Vector128<uint> addend, Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> ShiftRightLogicalRoundedAdd(Vector128<ulong> addend, Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v64u8_v64u8_u8")]
        public static extern Vector64<byte> ShiftRightLogicalRoundedAdd(Vector64<byte> addend, Vector64<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v64i16_v64i16_u8")]
        public static extern Vector64<short> ShiftRightLogicalRoundedAdd(Vector64<short> addend, Vector64<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v64i32_v64i32_u8")]
        public static extern Vector64<int> ShiftRightLogicalRoundedAdd(Vector64<int> addend, Vector64<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v64i8_v64i8_u8")]
        public static extern Vector64<sbyte> ShiftRightLogicalRoundedAdd(Vector64<sbyte> addend, Vector64<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v64u16_v64u16_u8")]
        public static extern Vector64<ushort> ShiftRightLogicalRoundedAdd(Vector64<ushort> addend, Vector64<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAdd_v64u32_v64u32_u8")]
        public static extern Vector64<uint> ShiftRightLogicalRoundedAdd(Vector64<uint> addend, Vector64<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAddScalar_v64i64_v64i64_u8")]
        public static extern Vector64<long> ShiftRightLogicalRoundedAddScalar(Vector64<long> addend, Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedAddScalar_v64u64_v64u64_u8")]
        public static extern Vector64<ulong> ShiftRightLogicalRoundedAddScalar(Vector64<ulong> addend, Vector64<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingLower_v128i16_u8")]
        public static extern Vector64<sbyte> ShiftRightLogicalRoundedNarrowingLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingLower_v128i32_u8")]
        public static extern Vector64<short> ShiftRightLogicalRoundedNarrowingLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingLower_v128i64_u8")]
        public static extern Vector64<int> ShiftRightLogicalRoundedNarrowingLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingLower_v128u16_u8")]
        public static extern Vector64<byte> ShiftRightLogicalRoundedNarrowingLower(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingLower_v128u32_u8")]
        public static extern Vector64<ushort> ShiftRightLogicalRoundedNarrowingLower(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingLower_v128u64_u8")]
        public static extern Vector64<uint> ShiftRightLogicalRoundedNarrowingLower(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateLower_v128i16_u8")]
        public static extern Vector64<sbyte> ShiftRightLogicalRoundedNarrowingSaturateLower(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateLower_v128i32_u8")]
        public static extern Vector64<short> ShiftRightLogicalRoundedNarrowingSaturateLower(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateLower_v128i64_u8")]
        public static extern Vector64<int> ShiftRightLogicalRoundedNarrowingSaturateLower(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateLower_v128u16_u8")]
        public static extern Vector64<byte> ShiftRightLogicalRoundedNarrowingSaturateLower(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateLower_v128u32_u8")]
        public static extern Vector64<ushort> ShiftRightLogicalRoundedNarrowingSaturateLower(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateLower_v128u64_u8")]
        public static extern Vector64<uint> ShiftRightLogicalRoundedNarrowingSaturateLower(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateUpper_v64u8_v128u16_u8")]
        public static extern Vector128<byte> ShiftRightLogicalRoundedNarrowingSaturateUpper(Vector64<byte> lower, Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateUpper_v64i16_v128i32_u8")]
        public static extern Vector128<short> ShiftRightLogicalRoundedNarrowingSaturateUpper(Vector64<short> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateUpper_v64i32_v128i64_u8")]
        public static extern Vector128<int> ShiftRightLogicalRoundedNarrowingSaturateUpper(Vector64<int> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateUpper_v64i8_v128i16_u8")]
        public static extern Vector128<sbyte> ShiftRightLogicalRoundedNarrowingSaturateUpper(Vector64<sbyte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateUpper_v64u16_v128u32_u8")]
        public static extern Vector128<ushort> ShiftRightLogicalRoundedNarrowingSaturateUpper(Vector64<ushort> lower, Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingSaturateUpper_v64u32_v128u64_u8")]
        public static extern Vector128<uint> ShiftRightLogicalRoundedNarrowingSaturateUpper(Vector64<uint> lower, Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingUpper_v64u8_v128u16_u8")]
        public static extern Vector128<byte> ShiftRightLogicalRoundedNarrowingUpper(Vector64<byte> lower, Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingUpper_v64i16_v128i32_u8")]
        public static extern Vector128<short> ShiftRightLogicalRoundedNarrowingUpper(Vector64<short> lower, Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingUpper_v64i32_v128i64_u8")]
        public static extern Vector128<int> ShiftRightLogicalRoundedNarrowingUpper(Vector64<int> lower, Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingUpper_v64i8_v128i16_u8")]
        public static extern Vector128<sbyte> ShiftRightLogicalRoundedNarrowingUpper(Vector64<sbyte> lower, Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingUpper_v64u16_v128u32_u8")]
        public static extern Vector128<ushort> ShiftRightLogicalRoundedNarrowingUpper(Vector64<ushort> lower, Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedNarrowingUpper_v64u32_v128u64_u8")]
        public static extern Vector128<uint> ShiftRightLogicalRoundedNarrowingUpper(Vector64<uint> lower, Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedScalar_v64i64_u8")]
        public static extern Vector64<long> ShiftRightLogicalRoundedScalar(Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalRoundedScalar_v64u64_u8")]
        public static extern Vector64<ulong> ShiftRightLogicalRoundedScalar(Vector64<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalScalar_v64i64_u8")]
        public static extern Vector64<long> ShiftRightLogicalScalar(Vector64<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogicalScalar_v64u64_u8")]
        public static extern Vector64<ulong> ShiftRightLogicalScalar(Vector64<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_SignExtendWideningLower_v64i16")]
        public static extern Vector128<int> SignExtendWideningLower(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_SignExtendWideningLower_v64i32")]
        public static extern Vector128<long> SignExtendWideningLower(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_SignExtendWideningLower_v64i8")]
        public static extern Vector128<short> SignExtendWideningLower(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_SignExtendWideningUpper_v128i16")]
        public static extern Vector128<int> SignExtendWideningUpper(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_SignExtendWideningUpper_v128i32")]
        public static extern Vector128<long> SignExtendWideningUpper(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_SignExtendWideningUpper_v128i8")]
        public static extern Vector128<short> SignExtendWideningUpper(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_SqrtScalar_v64f64")]
        public static extern Vector64<double> SqrtScalar(Vector64<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_SqrtScalar_v64f32")]
        public static extern Vector64<float> SqrtScalar(Vector64<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v64u8_v64u8")]
        public static extern Vector64<byte> Subtract(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v64i16_v64i16")]
        public static extern Vector64<short> Subtract(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v64i32_v64i32")]
        public static extern Vector64<int> Subtract(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v64i8_v64i8")]
        public static extern Vector64<sbyte> Subtract(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v64f32_v64f32")]
        public static extern Vector64<float> Subtract(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v64u16_v64u16")]
        public static extern Vector64<ushort> Subtract(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v64u32_v64u32")]
        public static extern Vector64<uint> Subtract(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingLower_v128i16_v128i16")]
        public static extern Vector64<sbyte> SubtractHighNarrowingLower(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingLower_v128i32_v128i32")]
        public static extern Vector64<short> SubtractHighNarrowingLower(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingLower_v128i64_v128i64")]
        public static extern Vector64<int> SubtractHighNarrowingLower(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingLower_v128u16_v128u16")]
        public static extern Vector64<byte> SubtractHighNarrowingLower(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingLower_v128u32_v128u32")]
        public static extern Vector64<ushort> SubtractHighNarrowingLower(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingLower_v128u64_v128u64")]
        public static extern Vector64<uint> SubtractHighNarrowingLower(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingUpper_v64u8_v128u16_v128u16")]
        public static extern Vector128<byte> SubtractHighNarrowingUpper(Vector64<byte> lower, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingUpper_v64i16_v128i32_v128i32")]
        public static extern Vector128<short> SubtractHighNarrowingUpper(Vector64<short> lower, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingUpper_v64i32_v128i64_v128i64")]
        public static extern Vector128<int> SubtractHighNarrowingUpper(Vector64<int> lower, Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingUpper_v64i8_v128i16_v128i16")]
        public static extern Vector128<sbyte> SubtractHighNarrowingUpper(Vector64<sbyte> lower, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingUpper_v64u16_v128u32_v128u32")]
        public static extern Vector128<ushort> SubtractHighNarrowingUpper(Vector64<ushort> lower, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractHighNarrowingUpper_v64u32_v128u64_v128u64")]
        public static extern Vector128<uint> SubtractHighNarrowingUpper(Vector64<uint> lower, Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingLower_v128i16_v128i16")]
        public static extern Vector64<sbyte> SubtractRoundedHighNarrowingLower(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingLower_v128i32_v128i32")]
        public static extern Vector64<short> SubtractRoundedHighNarrowingLower(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingLower_v128i64_v128i64")]
        public static extern Vector64<int> SubtractRoundedHighNarrowingLower(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingLower_v128u16_v128u16")]
        public static extern Vector64<byte> SubtractRoundedHighNarrowingLower(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingLower_v128u32_v128u32")]
        public static extern Vector64<ushort> SubtractRoundedHighNarrowingLower(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingLower_v128u64_v128u64")]
        public static extern Vector64<uint> SubtractRoundedHighNarrowingLower(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingUpper_v64u8_v128u16_v128u16")]
        public static extern Vector128<byte> SubtractRoundedHighNarrowingUpper(Vector64<byte> lower, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingUpper_v64i16_v128i32_v128i32")]
        public static extern Vector128<short> SubtractRoundedHighNarrowingUpper(Vector64<short> lower, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingUpper_v64i32_v128i64_v128i64")]
        public static extern Vector128<int> SubtractRoundedHighNarrowingUpper(Vector64<int> lower, Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingUpper_v64i8_v128i16_v128i16")]
        public static extern Vector128<sbyte> SubtractRoundedHighNarrowingUpper(Vector64<sbyte> lower, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingUpper_v64u16_v128u32_v128u32")]
        public static extern Vector128<ushort> SubtractRoundedHighNarrowingUpper(Vector64<ushort> lower, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractRoundedHighNarrowingUpper_v64u32_v128u64_v128u64")]
        public static extern Vector128<uint> SubtractRoundedHighNarrowingUpper(Vector64<uint> lower, Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v64u8_v64u8")]
        public static extern Vector64<byte> SubtractSaturate(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v64i16_v64i16")]
        public static extern Vector64<short> SubtractSaturate(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v64i32_v64i32")]
        public static extern Vector64<int> SubtractSaturate(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v64i8_v64i8")]
        public static extern Vector64<sbyte> SubtractSaturate(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v64u16_v64u16")]
        public static extern Vector64<ushort> SubtractSaturate(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v64u32_v64u32")]
        public static extern Vector64<uint> SubtractSaturate(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturateScalar_v64i64_v64i64")]
        public static extern Vector64<long> SubtractSaturateScalar(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturateScalar_v64u64_v64u64")]
        public static extern Vector64<ulong> SubtractSaturateScalar(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractScalar_v64f64_v64f64")]
        public static extern Vector64<double> SubtractScalar(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractScalar_v64i64_v64i64")]
        public static extern Vector64<long> SubtractScalar(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractScalar_v64f32_v64f32")]
        public static extern Vector64<float> SubtractScalar(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractScalar_v64u64_v64u64")]
        public static extern Vector64<ulong> SubtractScalar(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v128i16_v64i8")]
        public static extern Vector128<short> SubtractWideningLower(Vector128<short> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v128i32_v64i16")]
        public static extern Vector128<int> SubtractWideningLower(Vector128<int> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v128i64_v64i32")]
        public static extern Vector128<long> SubtractWideningLower(Vector128<long> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v128u16_v64u8")]
        public static extern Vector128<ushort> SubtractWideningLower(Vector128<ushort> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v128u32_v64u16")]
        public static extern Vector128<uint> SubtractWideningLower(Vector128<uint> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v128u64_v64u32")]
        public static extern Vector128<ulong> SubtractWideningLower(Vector128<ulong> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v64u8_v64u8")]
        public static extern Vector128<ushort> SubtractWideningLower(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v64i16_v64i16")]
        public static extern Vector128<int> SubtractWideningLower(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v64i32_v64i32")]
        public static extern Vector128<long> SubtractWideningLower(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v64i8_v64i8")]
        public static extern Vector128<short> SubtractWideningLower(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v64u16_v64u16")]
        public static extern Vector128<uint> SubtractWideningLower(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningLower_v64u32_v64u32")]
        public static extern Vector128<ulong> SubtractWideningLower(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128u8_v128u8")]
        public static extern Vector128<ushort> SubtractWideningUpper(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128i16_v128i16")]
        public static extern Vector128<int> SubtractWideningUpper(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128i16_v128i8")]
        public static extern Vector128<short> SubtractWideningUpper(Vector128<short> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128i32_v128i16")]
        public static extern Vector128<int> SubtractWideningUpper(Vector128<int> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128i32_v128i32")]
        public static extern Vector128<long> SubtractWideningUpper(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128i64_v128i32")]
        public static extern Vector128<long> SubtractWideningUpper(Vector128<long> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128i8_v128i8")]
        public static extern Vector128<short> SubtractWideningUpper(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128u16_v128u8")]
        public static extern Vector128<ushort> SubtractWideningUpper(Vector128<ushort> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128u16_v128u16")]
        public static extern Vector128<uint> SubtractWideningUpper(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128u32_v128u16")]
        public static extern Vector128<uint> SubtractWideningUpper(Vector128<uint> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128u32_v128u32")]
        public static extern Vector128<ulong> SubtractWideningUpper(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractWideningUpper_v128u64_v128u32")]
        public static extern Vector128<ulong> SubtractWideningUpper(Vector128<ulong> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_VectorTableLookup_v128u8_v64u8")]
        public static extern Vector64<byte> VectorTableLookup(Vector128<byte> table, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_VectorTableLookup_v128i8_v64i8")]
        public static extern Vector64<sbyte> VectorTableLookup(Vector128<sbyte> table, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_Lookup2_v128u8_v128u8_v64u8")]
        private static extern Vector64<byte> Lookup2(Vector128<byte> table1, Vector128<byte> table2, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_Lookup2_v128i8_v128i8_v64i8")]
        private static extern Vector64<sbyte> Lookup2(Vector128<sbyte> table1, Vector128<sbyte> table2, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_Lookup3_v128u8_v128u8_v128u8_v64u8")]
        private static extern Vector64<byte> Lookup3(Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_Lookup3_v128i8_v128i8_v128i8_v64i8")]
        private static extern Vector64<sbyte> Lookup3(Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_Lookup4_v128u8_v128u8_v128u8_v128u8_v64u8")]
        private static extern Vector64<byte> Lookup4(Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector128<byte> table4, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_Lookup4_v128i8_v128i8_v128i8_v128i8_v64i8")]
        private static extern Vector64<sbyte> Lookup4(Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector128<sbyte> table4, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_VectorTableLookupExtension_v64u8_v128u8_v64u8")]
        public static extern Vector64<byte> VectorTableLookupExtension(Vector64<byte> defaultValues, Vector128<byte> table, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_LookupExtension2_v64u8_v128u8_v128u8_v64u8")]
        private static extern Vector64<byte> LookupExtension2(Vector64<byte> defaultValues, Vector128<byte> table1, Vector128<byte> table2, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_LookupExtension3_v64u8_v128u8_v128u8_v128u8_v64u8")]
        private static extern Vector64<byte> LookupExtension3(Vector64<byte> defaultValues, Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_LookupExtension4_v64u8_v128u8_v128u8_v128u8_v128u8_v64u8")]
        private static extern Vector64<byte> LookupExtension4(Vector64<byte> defaultValues, Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector128<byte> table4, Vector64<byte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_VectorTableLookupExtension_v64i8_v128i8_v64i8")]
        public static extern Vector64<sbyte> VectorTableLookupExtension(Vector64<sbyte> defaultValues, Vector128<sbyte> table, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_LookupExtension2_v64i8_v128i8_v128i8_v64i8")]
        private static extern Vector64<sbyte> LookupExtension2(Vector64<sbyte> defaultValues, Vector128<sbyte> table1, Vector128<sbyte> table2, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_LookupExtension3_v64i8_v128i8_v128i8_v128i8_v64i8")]
        private static extern Vector64<sbyte> LookupExtension3(Vector64<sbyte> defaultValues, Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_LookupExtension4_v64i8_v128i8_v128i8_v128i8_v128i8_v64i8")]
        private static extern Vector64<sbyte> LookupExtension4(Vector64<sbyte> defaultValues, Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector128<sbyte> table4, Vector64<sbyte> byteIndexes);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64u8_v64u8")]
        public static extern Vector64<byte> Xor(Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64f64_v64f64")]
        public static extern Vector64<double> Xor(Vector64<double> left, Vector64<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64i16_v64i16")]
        public static extern Vector64<short> Xor(Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64i32_v64i32")]
        public static extern Vector64<int> Xor(Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64i64_v64i64")]
        public static extern Vector64<long> Xor(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64i8_v64i8")]
        public static extern Vector64<sbyte> Xor(Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64f32_v64f32")]
        public static extern Vector64<float> Xor(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64u16_v64u16")]
        public static extern Vector64<ushort> Xor(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64u32_v64u32")]
        public static extern Vector64<uint> Xor(Vector64<uint> left, Vector64<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v64u64_v64u64")]
        public static extern Vector64<ulong> Xor(Vector64<ulong> left, Vector64<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningLower_v64u8")]
        public static extern Vector128<ushort> ZeroExtendWideningLower(Vector64<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningLower_v64i16")]
        public static extern Vector128<int> ZeroExtendWideningLower(Vector64<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningLower_v64i32")]
        public static extern Vector128<long> ZeroExtendWideningLower(Vector64<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningLower_v64i8")]
        public static extern Vector128<short> ZeroExtendWideningLower(Vector64<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningLower_v64u16")]
        public static extern Vector128<uint> ZeroExtendWideningLower(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningLower_v64u32")]
        public static extern Vector128<ulong> ZeroExtendWideningLower(Vector64<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningUpper_v128u8")]
        public static extern Vector128<ushort> ZeroExtendWideningUpper(Vector128<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningUpper_v128i16")]
        public static extern Vector128<int> ZeroExtendWideningUpper(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningUpper_v128i32")]
        public static extern Vector128<long> ZeroExtendWideningUpper(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningUpper_v128i8")]
        public static extern Vector128<short> ZeroExtendWideningUpper(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningUpper_v128u16")]
        public static extern Vector128<uint> ZeroExtendWideningUpper(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ZeroExtendWideningUpper_v128u32")]
        public static extern Vector128<ulong> ZeroExtendWideningUpper(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128i8_v128i8")]
        public static extern Vector128<sbyte> Add(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128u8_v128u8")]
        public static extern Vector128<byte> Add(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128i16_v128i16")]
        public static extern Vector128<short> Add(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128u16_v128u16")]
        public static extern Vector128<ushort> Add(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128i32_v128i32")]
        public static extern Vector128<int> Add(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128u32_v128u32")]
        public static extern Vector128<uint> Add(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128i64_v128i64")]
        public static extern Vector128<long> Add(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128u64_v128u64")]
        public static extern Vector128<ulong> Add(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Add_v128f32_v128f32")]
        public static extern Vector128<float> Add(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128i8_v128i8")]
        public static extern Vector128<sbyte> Subtract(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128u8_v128u8")]
        public static extern Vector128<byte> Subtract(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128i16_v128i16")]
        public static extern Vector128<short> Subtract(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128u16_v128u16")]
        public static extern Vector128<ushort> Subtract(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128i32_v128i32")]
        public static extern Vector128<int> Subtract(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128u32_v128u32")]
        public static extern Vector128<uint> Subtract(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128i64_v128i64")]
        public static extern Vector128<long> Subtract(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128u64_v128u64")]
        public static extern Vector128<ulong> Subtract(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Subtract_v128f32_v128f32")]
        public static extern Vector128<float> Subtract(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v128i8_v128i8")]
        public static extern Vector128<sbyte> Multiply(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v128u8_v128u8")]
        public static extern Vector128<byte> Multiply(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v128i16_v128i16")]
        public static extern Vector128<short> Multiply(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v128u16_v128u16")]
        public static extern Vector128<ushort> Multiply(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v128i32_v128i32")]
        public static extern Vector128<int> Multiply(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v128u32_v128u32")]
        public static extern Vector128<uint> Multiply(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Multiply_v128f32_v128f32")]
        public static extern Vector128<float> Multiply(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> AddSaturate(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128u8_v128u8")]
        public static extern Vector128<byte> AddSaturate(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128i16_v128i16")]
        public static extern Vector128<short> AddSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128u16_v128u16")]
        public static extern Vector128<ushort> AddSaturate(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128i32_v128i32")]
        public static extern Vector128<int> AddSaturate(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128u32_v128u32")]
        public static extern Vector128<uint> AddSaturate(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128i64_v128i64")]
        public static extern Vector128<long> AddSaturate(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AddSaturate_v128u64_v128u64")]
        public static extern Vector128<ulong> AddSaturate(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128i8_v128i8")]
        public static extern Vector128<sbyte> SubtractSaturate(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128u8_v128u8")]
        public static extern Vector128<byte> SubtractSaturate(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128i16_v128i16")]
        public static extern Vector128<short> SubtractSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128u16_v128u16")]
        public static extern Vector128<ushort> SubtractSaturate(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128i32_v128i32")]
        public static extern Vector128<int> SubtractSaturate(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128u32_v128u32")]
        public static extern Vector128<uint> SubtractSaturate(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128i64_v128i64")]
        public static extern Vector128<long> SubtractSaturate(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_SubtractSaturate_v128u64_v128u64")]
        public static extern Vector128<ulong> SubtractSaturate(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128i8_v128i8")]
        public static extern Vector128<sbyte> And(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128u8_v128u8")]
        public static extern Vector128<byte> And(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128i16_v128i16")]
        public static extern Vector128<short> And(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128u16_v128u16")]
        public static extern Vector128<ushort> And(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128i32_v128i32")]
        public static extern Vector128<int> And(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128u32_v128u32")]
        public static extern Vector128<uint> And(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128i64_v128i64")]
        public static extern Vector128<long> And(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128u64_v128u64")]
        public static extern Vector128<ulong> And(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128f32_v128f32")]
        public static extern Vector128<float> And(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_And_v128f64_v128f64")]
        public static extern Vector128<double> And(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128i8_v128i8")]
        public static extern Vector128<sbyte> Or(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128u8_v128u8")]
        public static extern Vector128<byte> Or(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128i16_v128i16")]
        public static extern Vector128<short> Or(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128u16_v128u16")]
        public static extern Vector128<ushort> Or(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128i32_v128i32")]
        public static extern Vector128<int> Or(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128u32_v128u32")]
        public static extern Vector128<uint> Or(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128i64_v128i64")]
        public static extern Vector128<long> Or(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128u64_v128u64")]
        public static extern Vector128<ulong> Or(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128f32_v128f32")]
        public static extern Vector128<float> Or(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Or_v128f64_v128f64")]
        public static extern Vector128<double> Or(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128i8_v128i8")]
        public static extern Vector128<sbyte> Xor(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128u8_v128u8")]
        public static extern Vector128<byte> Xor(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128i16_v128i16")]
        public static extern Vector128<short> Xor(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128u16_v128u16")]
        public static extern Vector128<ushort> Xor(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128i32_v128i32")]
        public static extern Vector128<int> Xor(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128u32_v128u32")]
        public static extern Vector128<uint> Xor(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128i64_v128i64")]
        public static extern Vector128<long> Xor(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128u64_v128u64")]
        public static extern Vector128<ulong> Xor(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128f32_v128f32")]
        public static extern Vector128<float> Xor(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Xor_v128f64_v128f64")]
        public static extern Vector128<double> Xor(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128i8_v128i8")]
        public static extern Vector128<sbyte> BitwiseClear(Vector128<sbyte> value, Vector128<sbyte> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128u8_v128u8")]
        public static extern Vector128<byte> BitwiseClear(Vector128<byte> value, Vector128<byte> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128i16_v128i16")]
        public static extern Vector128<short> BitwiseClear(Vector128<short> value, Vector128<short> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128u16_v128u16")]
        public static extern Vector128<ushort> BitwiseClear(Vector128<ushort> value, Vector128<ushort> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128i32_v128i32")]
        public static extern Vector128<int> BitwiseClear(Vector128<int> value, Vector128<int> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128u32_v128u32")]
        public static extern Vector128<uint> BitwiseClear(Vector128<uint> value, Vector128<uint> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128i64_v128i64")]
        public static extern Vector128<long> BitwiseClear(Vector128<long> value, Vector128<long> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128u64_v128u64")]
        public static extern Vector128<ulong> BitwiseClear(Vector128<ulong> value, Vector128<ulong> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128f32_v128f32")]
        public static extern Vector128<float> BitwiseClear(Vector128<float> value, Vector128<float> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseClear_v128f64_v128f64")]
        public static extern Vector128<double> BitwiseClear(Vector128<double> value, Vector128<double> mask);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128i8_v128i8")]
        public static extern Vector128<sbyte> OrNot(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128u8_v128u8")]
        public static extern Vector128<byte> OrNot(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128i16_v128i16")]
        public static extern Vector128<short> OrNot(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128u16_v128u16")]
        public static extern Vector128<ushort> OrNot(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128i32_v128i32")]
        public static extern Vector128<int> OrNot(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128u32_v128u32")]
        public static extern Vector128<uint> OrNot(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128i64_v128i64")]
        public static extern Vector128<long> OrNot(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128u64_v128u64")]
        public static extern Vector128<ulong> OrNot(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128f32_v128f32")]
        public static extern Vector128<float> OrNot(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_OrNot_v128f64_v128f64")]
        public static extern Vector128<double> OrNot(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128i8")]
        public static extern Vector128<sbyte> Not(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128u8")]
        public static extern Vector128<byte> Not(Vector128<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128i16")]
        public static extern Vector128<short> Not(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128u16")]
        public static extern Vector128<ushort> Not(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128i32")]
        public static extern Vector128<int> Not(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128u32")]
        public static extern Vector128<uint> Not(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128i64")]
        public static extern Vector128<long> Not(Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128u64")]
        public static extern Vector128<ulong> Not(Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128f32")]
        public static extern Vector128<float> Not(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Not_v128f64")]
        public static extern Vector128<double> Not(Vector128<double> value);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128i8_v128i8_v128i8")]
        public static extern Vector128<sbyte> BitwiseSelect(Vector128<sbyte> select, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128u8_v128u8_v128u8")]
        public static extern Vector128<byte> BitwiseSelect(Vector128<byte> select, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> BitwiseSelect(Vector128<short> select, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> BitwiseSelect(Vector128<ushort> select, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> BitwiseSelect(Vector128<int> select, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> BitwiseSelect(Vector128<uint> select, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128i64_v128i64_v128i64")]
        public static extern Vector128<long> BitwiseSelect(Vector128<long> select, Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> BitwiseSelect(Vector128<ulong> select, Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> BitwiseSelect(Vector128<float> select, Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_BitwiseSelect_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> BitwiseSelect(Vector128<double> select, Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v128i8")]
        public static extern Vector128<byte> Abs(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v128i16")]
        public static extern Vector128<ushort> Abs(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v128i32")]
        public static extern Vector128<uint> Abs(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Abs_v128f32")]
        public static extern Vector128<float> Abs(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v128i8")]
        public static extern Vector128<sbyte> Negate(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v128i16")]
        public static extern Vector128<short> Negate(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v128i32")]
        public static extern Vector128<int> Negate(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Negate_v128f32")]
        public static extern Vector128<float> Negate(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v128i8_v128i8")]
        public static extern Vector128<sbyte> Min(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v128u8_v128u8")]
        public static extern Vector128<byte> Min(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v128i16_v128i16")]
        public static extern Vector128<short> Min(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v128u16_v128u16")]
        public static extern Vector128<ushort> Min(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v128i32_v128i32")]
        public static extern Vector128<int> Min(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v128u32_v128u32")]
        public static extern Vector128<uint> Min(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Min_v128f32_v128f32")]
        public static extern Vector128<float> Min(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v128i8_v128i8")]
        public static extern Vector128<sbyte> Max(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v128u8_v128u8")]
        public static extern Vector128<byte> Max(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v128i16_v128i16")]
        public static extern Vector128<short> Max(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v128u16_v128u16")]
        public static extern Vector128<ushort> Max(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v128i32_v128i32")]
        public static extern Vector128<int> Max(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v128u32_v128u32")]
        public static extern Vector128<uint> Max(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_Max_v128f32_v128f32")]
        public static extern Vector128<float> Max(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MinNumber_v128f32_v128f32")]
        public static extern Vector128<float> MinNumber(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MaxNumber_v128f32_v128f32")]
        public static extern Vector128<float> MaxNumber(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareEqual(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v128u8_v128u8")]
        public static extern Vector128<byte> CompareEqual(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v128i16_v128i16")]
        public static extern Vector128<short> CompareEqual(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v128i32_v128i32")]
        public static extern Vector128<int> CompareEqual(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v128u32_v128u32")]
        public static extern Vector128<uint> CompareEqual(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareGreaterThan(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v128u8_v128u8")]
        public static extern Vector128<byte> CompareGreaterThan(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v128i16_v128i16")]
        public static extern Vector128<short> CompareGreaterThan(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareGreaterThan(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v128i32_v128i32")]
        public static extern Vector128<int> CompareGreaterThan(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v128u32_v128u32")]
        public static extern Vector128<uint> CompareGreaterThan(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareGreaterThanOrEqual(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v128u8_v128u8")]
        public static extern Vector128<byte> CompareGreaterThanOrEqual(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v128i16_v128i16")]
        public static extern Vector128<short> CompareGreaterThanOrEqual(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareGreaterThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v128i32_v128i32")]
        public static extern Vector128<int> CompareGreaterThanOrEqual(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v128u32_v128u32")]
        public static extern Vector128<uint> CompareGreaterThanOrEqual(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareGreaterThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareLessThan(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v128u8_v128u8")]
        public static extern Vector128<byte> CompareLessThan(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v128i16_v128i16")]
        public static extern Vector128<short> CompareLessThan(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareLessThan(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v128i32_v128i32")]
        public static extern Vector128<int> CompareLessThan(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v128u32_v128u32")]
        public static extern Vector128<uint> CompareLessThan(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareLessThanOrEqual(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v128u8_v128u8")]
        public static extern Vector128<byte> CompareLessThanOrEqual(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v128i16_v128i16")]
        public static extern Vector128<short> CompareLessThanOrEqual(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareLessThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v128i32_v128i32")]
        public static extern Vector128<int> CompareLessThanOrEqual(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v128u32_v128u32")]
        public static extern Vector128<uint> CompareLessThanOrEqual(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareLessThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v128i8_v128i8")]
        public static extern Vector128<sbyte> CompareTest(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v128u8_v128u8")]
        public static extern Vector128<byte> CompareTest(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v128i16_v128i16")]
        public static extern Vector128<short> CompareTest(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareTest(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v128i32_v128i32")]
        public static extern Vector128<int> CompareTest(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_CompareTest_v128u32_v128u32")]
        public static extern Vector128<uint> CompareTest(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v128i8_v128i8")]
        public static extern Vector128<byte> AbsoluteDifference(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v128u8_v128u8")]
        public static extern Vector128<byte> AbsoluteDifference(Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v128i16_v128i16")]
        public static extern Vector128<ushort> AbsoluteDifference(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v128u16_v128u16")]
        public static extern Vector128<ushort> AbsoluteDifference(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v128i32_v128i32")]
        public static extern Vector128<uint> AbsoluteDifference(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v128u32_v128u32")]
        public static extern Vector128<uint> AbsoluteDifference(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_AbsoluteDifference_v128f32_v128f32")]
        public static extern Vector128<float> AbsoluteDifference(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v128i8_v128i8_v128i8")]
        public static extern Vector128<sbyte> MultiplyAdd(Vector128<sbyte> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v128u8_v128u8_v128u8")]
        public static extern Vector128<byte> MultiplyAdd(Vector128<byte> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyAdd(Vector128<short> addend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> MultiplyAdd(Vector128<ushort> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> MultiplyAdd(Vector128<int> addend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplyAdd_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> MultiplyAdd(Vector128<uint> addend, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v128i8_v128i8_v128i8")]
        public static extern Vector128<sbyte> MultiplySubtract(Vector128<sbyte> minuend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v128u8_v128u8_v128u8")]
        public static extern Vector128<byte> MultiplySubtract(Vector128<byte> minuend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> MultiplySubtract(Vector128<short> minuend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> MultiplySubtract(Vector128<ushort> minuend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> MultiplySubtract(Vector128<int> minuend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_AdvSimd_MultiplySubtract_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> MultiplySubtract(Vector128<uint> minuend, Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplyAdd_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> FusedMultiplyAdd(Vector128<float> addend, Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_FusedMultiplySubtract_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> FusedMultiplySubtract(Vector128<float> minuend, Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalEstimate_v128f32")]
        public static extern Vector128<float> ReciprocalEstimate(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalEstimate_v128u32")]
        public static extern Vector128<uint> ReciprocalEstimate(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalSquareRootEstimate_v128f32")]
        public static extern Vector128<float> ReciprocalSquareRootEstimate(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalSquareRootEstimate_v128u32")]
        public static extern Vector128<uint> ReciprocalSquareRootEstimate(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalStep_v128f32_v128f32")]
        public static extern Vector128<float> ReciprocalStep(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_ReciprocalSquareRootStep_v128f32_v128f32")]
        public static extern Vector128<float> ReciprocalSquareRootStep(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftLeftLogical(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v128u8_u8")]
        public static extern Vector128<byte> ShiftLeftLogical(Vector128<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v128i16_u8")]
        public static extern Vector128<short> ShiftLeftLogical(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v128u16_u8")]
        public static extern Vector128<ushort> ShiftLeftLogical(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v128u32_u8")]
        public static extern Vector128<uint> ShiftLeftLogical(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v128i64_u8")]
        public static extern Vector128<long> ShiftLeftLogical(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLeftLogical_v128u64_u8")]
        public static extern Vector128<ulong> ShiftLeftLogical(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightLogical(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128u8_u8")]
        public static extern Vector128<byte> ShiftRightLogical(Vector128<byte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128i16_u8")]
        public static extern Vector128<short> ShiftRightLogical(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128u16_u8")]
        public static extern Vector128<ushort> ShiftRightLogical(Vector128<ushort> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128i32_u8")]
        public static extern Vector128<int> ShiftRightLogical(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128u32_u8")]
        public static extern Vector128<uint> ShiftRightLogical(Vector128<uint> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128i64_u8")]
        public static extern Vector128<long> ShiftRightLogical(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightLogical_v128u64_u8")]
        public static extern Vector128<ulong> ShiftRightLogical(Vector128<ulong> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmetic_v128i8_u8")]
        public static extern Vector128<sbyte> ShiftRightArithmetic(Vector128<sbyte> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmetic_v128i16_u8")]
        public static extern Vector128<short> ShiftRightArithmetic(Vector128<short> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmetic_v128i32_u8")]
        public static extern Vector128<int> ShiftRightArithmetic(Vector128<int> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftRightArithmetic_v128i64_u8")]
        public static extern Vector128<long> ShiftRightArithmetic(Vector128<long> value, [ConstantExpected] byte count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftLogical(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128u8_v128i8")]
        public static extern Vector128<byte> ShiftLogical(Vector128<byte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128i16_v128i16")]
        public static extern Vector128<short> ShiftLogical(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128u16_v128i16")]
        public static extern Vector128<ushort> ShiftLogical(Vector128<ushort> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128i32_v128i32")]
        public static extern Vector128<int> ShiftLogical(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128u32_v128i32")]
        public static extern Vector128<uint> ShiftLogical(Vector128<uint> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128i64_v128i64")]
        public static extern Vector128<long> ShiftLogical(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftLogical_v128u64_v128i64")]
        public static extern Vector128<ulong> ShiftLogical(Vector128<ulong> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmetic_v128i8_v128i8")]
        public static extern Vector128<sbyte> ShiftArithmetic(Vector128<sbyte> value, Vector128<sbyte> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmetic_v128i16_v128i16")]
        public static extern Vector128<short> ShiftArithmetic(Vector128<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmetic_v128i32_v128i32")]
        public static extern Vector128<int> ShiftArithmetic(Vector128<int> value, Vector128<int> count);

        [CS2X.Native("cs2x_arm_AdvSimd_ShiftArithmetic_v128i64_v128i64")]
        public static extern Vector128<long> ShiftArithmetic(Vector128<long> value, Vector128<long> count);

        [CS2X.Native("cs2x_arm_AdvSimd_PopCount_v128i8")]
        public static extern Vector128<sbyte> PopCount(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_PopCount_v128u8")]
        public static extern Vector128<byte> PopCount(Vector128<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v128i8")]
        public static extern Vector128<sbyte> LeadingZeroCount(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v128u8")]
        public static extern Vector128<byte> LeadingZeroCount(Vector128<byte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v128i16")]
        public static extern Vector128<short> LeadingZeroCount(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v128u16")]
        public static extern Vector128<ushort> LeadingZeroCount(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v128i32")]
        public static extern Vector128<int> LeadingZeroCount(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingZeroCount_v128u32")]
        public static extern Vector128<uint> LeadingZeroCount(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingSignCount_v128i8")]
        public static extern Vector128<sbyte> LeadingSignCount(Vector128<sbyte> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingSignCount_v128i16")]
        public static extern Vector128<short> LeadingSignCount(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_LeadingSignCount_v128i32")]
        public static extern Vector128<int> LeadingSignCount(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v128i16")]
        public static extern Vector128<short> ReverseElement8(Vector128<short> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v128u16")]
        public static extern Vector128<ushort> ReverseElement8(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v128i32")]
        public static extern Vector128<int> ReverseElement8(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v128u32")]
        public static extern Vector128<uint> ReverseElement8(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v128i64")]
        public static extern Vector128<long> ReverseElement8(Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement8_v128u64")]
        public static extern Vector128<ulong> ReverseElement8(Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v128i32")]
        public static extern Vector128<int> ReverseElement16(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v128u32")]
        public static extern Vector128<uint> ReverseElement16(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v128i64")]
        public static extern Vector128<long> ReverseElement16(Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement16_v128u64")]
        public static extern Vector128<ulong> ReverseElement16(Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement32_v128i64")]
        public static extern Vector128<long> ReverseElement32(Vector128<long> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ReverseElement32_v128u64")]
        public static extern Vector128<ulong> ReverseElement32(Vector128<ulong> value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector128_i8")]
        public static extern Vector128<sbyte> DuplicateToVector128(sbyte value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector128_u8")]
        public static extern Vector128<byte> DuplicateToVector128(byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector128_i16")]
        public static extern Vector128<short> DuplicateToVector128(short value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector128_u16")]
        public static extern Vector128<ushort> DuplicateToVector128(ushort value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector128_i32")]
        public static extern Vector128<int> DuplicateToVector128(int value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector128_u32")]
        public static extern Vector128<uint> DuplicateToVector128(uint value);

        [CS2X.Native("cs2x_arm_AdvSimd_DuplicateToVector128_f32")]
        public static extern Vector128<float> DuplicateToVector128(float value);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128i8_u8")]
        public static extern sbyte Extract(Vector128<sbyte> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128u8_u8")]
        public static extern byte Extract(Vector128<byte> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128i16_u8")]
        public static extern short Extract(Vector128<short> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128u16_u8")]
        public static extern ushort Extract(Vector128<ushort> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128i32_u8")]
        public static extern int Extract(Vector128<int> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128u32_u8")]
        public static extern uint Extract(Vector128<uint> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128i64_u8")]
        public static extern long Extract(Vector128<long> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128u64_u8")]
        public static extern ulong Extract(Vector128<ulong> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128f32_u8")]
        public static extern float Extract(Vector128<float> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Extract_v128f64_u8")]
        public static extern double Extract(Vector128<double> vector, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128i8_u8_i8")]
        public static extern Vector128<sbyte> Insert(Vector128<sbyte> vector, [ConstantExpected] byte index, sbyte data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128u8_u8_u8")]
        public static extern Vector128<byte> Insert(Vector128<byte> vector, [ConstantExpected] byte index, byte data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128i16_u8_i16")]
        public static extern Vector128<short> Insert(Vector128<short> vector, [ConstantExpected] byte index, short data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128u16_u8_u16")]
        public static extern Vector128<ushort> Insert(Vector128<ushort> vector, [ConstantExpected] byte index, ushort data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128i32_u8_i32")]
        public static extern Vector128<int> Insert(Vector128<int> vector, [ConstantExpected] byte index, int data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128u32_u8_u32")]
        public static extern Vector128<uint> Insert(Vector128<uint> vector, [ConstantExpected] byte index, uint data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128i64_u8_i64")]
        public static extern Vector128<long> Insert(Vector128<long> vector, [ConstantExpected] byte index, long data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128u64_u8_u64")]
        public static extern Vector128<ulong> Insert(Vector128<ulong> vector, [ConstantExpected] byte index, ulong data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128f32_u8_f32")]
        public static extern Vector128<float> Insert(Vector128<float> vector, [ConstantExpected] byte index, float data);

        [CS2X.Native("cs2x_arm_AdvSimd_Insert_v128f64_u8_f64")]
        public static extern Vector128<double> Insert(Vector128<double> vector, [ConstantExpected] byte index, double data);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> ExtractVector128(Vector128<sbyte> upper, Vector128<sbyte> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128u8_v128u8_u8")]
        public static extern Vector128<byte> ExtractVector128(Vector128<byte> upper, Vector128<byte> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128i16_v128i16_u8")]
        public static extern Vector128<short> ExtractVector128(Vector128<short> upper, Vector128<short> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> ExtractVector128(Vector128<ushort> upper, Vector128<ushort> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128i32_v128i32_u8")]
        public static extern Vector128<int> ExtractVector128(Vector128<int> upper, Vector128<int> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128u32_v128u32_u8")]
        public static extern Vector128<uint> ExtractVector128(Vector128<uint> upper, Vector128<uint> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128i64_v128i64_u8")]
        public static extern Vector128<long> ExtractVector128(Vector128<long> upper, Vector128<long> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> ExtractVector128(Vector128<ulong> upper, Vector128<ulong> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128f32_v128f32_u8")]
        public static extern Vector128<float> ExtractVector128(Vector128<float> upper, Vector128<float> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ExtractVector128_v128f64_v128f64_u8")]
        public static extern Vector128<double> ExtractVector128(Vector128<double> upper, Vector128<double> lower, [ConstantExpected] byte value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToZero_v128f32")]
        public static extern Vector128<int> ConvertToInt32RoundToZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToEven_v128f32")]
        public static extern Vector128<int> ConvertToInt32RoundToEven(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundAwayFromZero_v128f32")]
        public static extern Vector128<int> ConvertToInt32RoundAwayFromZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToNegativeInfinity_v128f32")]
        public static extern Vector128<int> ConvertToInt32RoundToNegativeInfinity(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToInt32RoundToPositiveInfinity_v128f32")]
        public static extern Vector128<int> ConvertToInt32RoundToPositiveInfinity(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToUInt32RoundToZero_v128f32")]
        public static extern Vector128<uint> ConvertToUInt32RoundToZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToSingle_v128i32")]
        public static extern Vector128<float> ConvertToSingle(Vector128<int> value);

        [CS2X.Native("cs2x_arm_AdvSimd_ConvertToSingle_v128u32")]
        public static extern Vector128<float> ConvertToSingle(Vector128<uint> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Floor_v128f32")]
        public static extern Vector128<float> Floor(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_Ceiling_v128f32")]
        public static extern Vector128<float> Ceiling(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNearest_v128f32")]
        public static extern Vector128<float> RoundToNearest(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToZero_v128f32")]
        public static extern Vector128<float> RoundToZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundAwayFromZero_v128f32")]
        public static extern Vector128<float> RoundAwayFromZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToNegativeInfinity_v128f32")]
        public static extern Vector128<float> RoundToNegativeInfinity(Vector128<float> value);

        [CS2X.Native("cs2x_arm_AdvSimd_RoundToPositiveInfinity_v128f32")]
        public static extern Vector128<float> RoundToPositiveInfinity(Vector128<float> value);

        public static Vector64<byte> VectorTableLookup((Vector128<byte>, Vector128<byte>) table, Vector64<byte> byteIndexes)
        {
            return Lookup2(table.Item1, table.Item2, byteIndexes);
        }

        public static Vector64<sbyte> VectorTableLookup((Vector128<sbyte>, Vector128<sbyte>) table, Vector64<sbyte> byteIndexes)
        {
            return Lookup2(table.Item1, table.Item2, byteIndexes);
        }

        public static Vector64<byte> VectorTableLookup((Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector64<byte> byteIndexes)
        {
            return Lookup3(table.Item1, table.Item2, table.Item3, byteIndexes);
        }

        public static Vector64<sbyte> VectorTableLookup((Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector64<sbyte> byteIndexes)
        {
            return Lookup3(table.Item1, table.Item2, table.Item3, byteIndexes);
        }

        public static Vector64<byte> VectorTableLookup((Vector128<byte>, Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector64<byte> byteIndexes)
        {
            return Lookup4(table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
        }

        public static Vector64<sbyte> VectorTableLookup((Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector64<sbyte> byteIndexes)
        {
            return Lookup4(table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
        }

        public static Vector64<byte> VectorTableLookupExtension(Vector64<byte> defaultValues, (Vector128<byte>, Vector128<byte>) table, Vector64<byte> byteIndexes)
        {
            return LookupExtension2(defaultValues, table.Item1, table.Item2, byteIndexes);
        }

        public static Vector64<byte> VectorTableLookupExtension(Vector64<byte> defaultValues, (Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector64<byte> byteIndexes)
        {
            return LookupExtension3(defaultValues, table.Item1, table.Item2, table.Item3, byteIndexes);
        }

        public static Vector64<byte> VectorTableLookupExtension(Vector64<byte> defaultValues, (Vector128<byte>, Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector64<byte> byteIndexes)
        {
            return LookupExtension4(defaultValues, table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
        }

        public static Vector64<sbyte> VectorTableLookupExtension(Vector64<sbyte> defaultValues, (Vector128<sbyte>, Vector128<sbyte>) table, Vector64<sbyte> byteIndexes)
        {
            return LookupExtension2(defaultValues, table.Item1, table.Item2, byteIndexes);
        }

        public static Vector64<sbyte> VectorTableLookupExtension(Vector64<sbyte> defaultValues, (Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector64<sbyte> byteIndexes)
        {
            return LookupExtension3(defaultValues, table.Item1, table.Item2, table.Item3, byteIndexes);
        }

        public static Vector64<sbyte> VectorTableLookupExtension(Vector64<sbyte> defaultValues, (Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector64<sbyte> byteIndexes)
        {
            return LookupExtension4(defaultValues, table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level armv8-a" and up.</summary>
        [CS2X.NativeFeature("intrinsics-arm-advsimd")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_AdvSimd_Arm64_IsSupported")] get; }

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareGreaterThan_v128f64_v128f64")]
            public static extern Vector128<double> AbsoluteCompareGreaterThan(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareGreaterThanOrEqual_v128f64_v128f64")]
            public static extern Vector128<double> AbsoluteCompareGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareGreaterThanOrEqualScalar_v64f64_v64f64")]
            public static extern Vector64<double> AbsoluteCompareGreaterThanOrEqualScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareGreaterThanOrEqualScalar_v64f32_v64f32")]
            public static extern Vector64<float> AbsoluteCompareGreaterThanOrEqualScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareGreaterThanScalar_v64f64_v64f64")]
            public static extern Vector64<double> AbsoluteCompareGreaterThanScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareGreaterThanScalar_v64f32_v64f32")]
            public static extern Vector64<float> AbsoluteCompareGreaterThanScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareLessThan_v128f64_v128f64")]
            public static extern Vector128<double> AbsoluteCompareLessThan(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareLessThanOrEqual_v128f64_v128f64")]
            public static extern Vector128<double> AbsoluteCompareLessThanOrEqual(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareLessThanOrEqualScalar_v64f64_v64f64")]
            public static extern Vector64<double> AbsoluteCompareLessThanOrEqualScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareLessThanOrEqualScalar_v64f32_v64f32")]
            public static extern Vector64<float> AbsoluteCompareLessThanOrEqualScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareLessThanScalar_v64f64_v64f64")]
            public static extern Vector64<double> AbsoluteCompareLessThanScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteCompareLessThanScalar_v64f32_v64f32")]
            public static extern Vector64<float> AbsoluteCompareLessThanScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteDifferenceScalar_v64f64_v64f64")]
            public static extern Vector64<double> AbsoluteDifferenceScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteDifferenceScalar_v64f32_v64f32")]
            public static extern Vector64<float> AbsoluteDifferenceScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsSaturate_v128i64")]
            public static extern Vector128<long> AbsSaturate(Vector128<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsSaturateScalar_v64i16")]
            public static extern Vector64<short> AbsSaturateScalar(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsSaturateScalar_v64i32")]
            public static extern Vector64<int> AbsSaturateScalar(Vector64<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsSaturateScalar_v64i64")]
            public static extern Vector64<long> AbsSaturateScalar(Vector64<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsSaturateScalar_v64i8")]
            public static extern Vector64<sbyte> AbsSaturateScalar(Vector64<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsScalar_v64i64")]
            public static extern Vector64<ulong> AbsScalar(Vector64<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v128u8")]
            public static extern Vector64<byte> AddAcross(Vector128<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v128i16")]
            public static extern Vector64<short> AddAcross(Vector128<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v128i32")]
            public static extern Vector64<int> AddAcross(Vector128<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v128i8")]
            public static extern Vector64<sbyte> AddAcross(Vector128<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v128u16")]
            public static extern Vector64<ushort> AddAcross(Vector128<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v128u32")]
            public static extern Vector64<uint> AddAcross(Vector128<uint> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v64u8")]
            public static extern Vector64<byte> AddAcross(Vector64<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v64i16")]
            public static extern Vector64<short> AddAcross(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v64i8")]
            public static extern Vector64<sbyte> AddAcross(Vector64<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcross_v64u16")]
            public static extern Vector64<ushort> AddAcross(Vector64<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v128u8")]
            public static extern Vector64<ushort> AddAcrossWidening(Vector128<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v128i16")]
            public static extern Vector64<int> AddAcrossWidening(Vector128<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v128i32")]
            public static extern Vector64<long> AddAcrossWidening(Vector128<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v128i8")]
            public static extern Vector64<short> AddAcrossWidening(Vector128<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v128u16")]
            public static extern Vector64<uint> AddAcrossWidening(Vector128<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v128u32")]
            public static extern Vector64<ulong> AddAcrossWidening(Vector128<uint> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v64u8")]
            public static extern Vector64<ushort> AddAcrossWidening(Vector64<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v64i16")]
            public static extern Vector64<int> AddAcrossWidening(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v64i8")]
            public static extern Vector64<short> AddAcrossWidening(Vector64<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddAcrossWidening_v64u16")]
            public static extern Vector64<uint> AddAcrossWidening(Vector64<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwiseScalar_v128f64")]
            public static extern Vector64<double> AddPairwiseScalar(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwiseScalar_v128i64")]
            public static extern Vector64<long> AddPairwiseScalar(Vector128<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwiseScalar_v128u64")]
            public static extern Vector64<ulong> AddPairwiseScalar(Vector128<ulong> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwiseScalar_v64f32")]
            public static extern Vector64<float> AddPairwiseScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128u8_v128i8")]
            public static extern Vector128<byte> AddSaturate(Vector128<byte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128i16_v128u16")]
            public static extern Vector128<short> AddSaturate(Vector128<short> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128i32_v128u32")]
            public static extern Vector128<int> AddSaturate(Vector128<int> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128i64_v128u64")]
            public static extern Vector128<long> AddSaturate(Vector128<long> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128i8_v128u8")]
            public static extern Vector128<sbyte> AddSaturate(Vector128<sbyte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128u16_v128i16")]
            public static extern Vector128<ushort> AddSaturate(Vector128<ushort> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128u32_v128i32")]
            public static extern Vector128<uint> AddSaturate(Vector128<uint> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v128u64_v128i64")]
            public static extern Vector128<ulong> AddSaturate(Vector128<ulong> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v64u8_v64i8")]
            public static extern Vector64<byte> AddSaturate(Vector64<byte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v64i16_v64u16")]
            public static extern Vector64<short> AddSaturate(Vector64<short> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v64i32_v64u32")]
            public static extern Vector64<int> AddSaturate(Vector64<int> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v64i8_v64u8")]
            public static extern Vector64<sbyte> AddSaturate(Vector64<sbyte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v64u16_v64i16")]
            public static extern Vector64<ushort> AddSaturate(Vector64<ushort> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturate_v64u32_v64i32")]
            public static extern Vector64<uint> AddSaturate(Vector64<uint> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64u8_v64u8")]
            public static extern Vector64<byte> AddSaturateScalar(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64u8_v64i8")]
            public static extern Vector64<byte> AddSaturateScalar(Vector64<byte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64i16_v64i16")]
            public static extern Vector64<short> AddSaturateScalar(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64i16_v64u16")]
            public static extern Vector64<short> AddSaturateScalar(Vector64<short> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64i32_v64i32")]
            public static extern Vector64<int> AddSaturateScalar(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64i32_v64u32")]
            public static extern Vector64<int> AddSaturateScalar(Vector64<int> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64i64_v64u64")]
            public static extern Vector64<long> AddSaturateScalar(Vector64<long> left, Vector64<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64i8_v64u8")]
            public static extern Vector64<sbyte> AddSaturateScalar(Vector64<sbyte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64i8_v64i8")]
            public static extern Vector64<sbyte> AddSaturateScalar(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64u16_v64i16")]
            public static extern Vector64<ushort> AddSaturateScalar(Vector64<ushort> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64u16_v64u16")]
            public static extern Vector64<ushort> AddSaturateScalar(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64u32_v64i32")]
            public static extern Vector64<uint> AddSaturateScalar(Vector64<uint> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64u32_v64u32")]
            public static extern Vector64<uint> AddSaturateScalar(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddSaturateScalar_v64u64_v64i64")]
            public static extern Vector64<ulong> AddSaturateScalar(Vector64<ulong> left, Vector64<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareEqualScalar_v64f64_v64f64")]
            public static extern Vector64<double> CompareEqualScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareEqualScalar_v64i64_v64i64")]
            public static extern Vector64<long> CompareEqualScalar(Vector64<long> left, Vector64<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareEqualScalar_v64f32_v64f32")]
            public static extern Vector64<float> CompareEqualScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareEqualScalar_v64u64_v64u64")]
            public static extern Vector64<ulong> CompareEqualScalar(Vector64<ulong> left, Vector64<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanOrEqualScalar_v64f64_v64f64")]
            public static extern Vector64<double> CompareGreaterThanOrEqualScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanOrEqualScalar_v64i64_v64i64")]
            public static extern Vector64<long> CompareGreaterThanOrEqualScalar(Vector64<long> left, Vector64<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanOrEqualScalar_v64f32_v64f32")]
            public static extern Vector64<float> CompareGreaterThanOrEqualScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanOrEqualScalar_v64u64_v64u64")]
            public static extern Vector64<ulong> CompareGreaterThanOrEqualScalar(Vector64<ulong> left, Vector64<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanScalar_v64f64_v64f64")]
            public static extern Vector64<double> CompareGreaterThanScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanScalar_v64i64_v64i64")]
            public static extern Vector64<long> CompareGreaterThanScalar(Vector64<long> left, Vector64<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanScalar_v64f32_v64f32")]
            public static extern Vector64<float> CompareGreaterThanScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanScalar_v64u64_v64u64")]
            public static extern Vector64<ulong> CompareGreaterThanScalar(Vector64<ulong> left, Vector64<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanOrEqualScalar_v64f64_v64f64")]
            public static extern Vector64<double> CompareLessThanOrEqualScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanOrEqualScalar_v64i64_v64i64")]
            public static extern Vector64<long> CompareLessThanOrEqualScalar(Vector64<long> left, Vector64<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanOrEqualScalar_v64f32_v64f32")]
            public static extern Vector64<float> CompareLessThanOrEqualScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanOrEqualScalar_v64u64_v64u64")]
            public static extern Vector64<ulong> CompareLessThanOrEqualScalar(Vector64<ulong> left, Vector64<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanScalar_v64f64_v64f64")]
            public static extern Vector64<double> CompareLessThanScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanScalar_v64i64_v64i64")]
            public static extern Vector64<long> CompareLessThanScalar(Vector64<long> left, Vector64<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanScalar_v64f32_v64f32")]
            public static extern Vector64<float> CompareLessThanScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanScalar_v64u64_v64u64")]
            public static extern Vector64<ulong> CompareLessThanScalar(Vector64<ulong> left, Vector64<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareTest_v128f64_v128f64")]
            public static extern Vector128<double> CompareTest(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareTest_v128i64_v128i64")]
            public static extern Vector128<long> CompareTest(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareTest_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareTest(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareTestScalar_v64f64_v64f64")]
            public static extern Vector64<double> CompareTestScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareTestScalar_v64i64_v64i64")]
            public static extern Vector64<long> CompareTestScalar(Vector64<long> left, Vector64<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareTestScalar_v64u64_v64u64")]
            public static extern Vector64<ulong> CompareTestScalar(Vector64<ulong> left, Vector64<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToDouble_v64f32")]
            public static extern Vector128<double> ConvertToDouble(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToDoubleScalar_v64i64")]
            public static extern Vector64<double> ConvertToDoubleScalar(Vector64<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToDoubleScalar_v64u64")]
            public static extern Vector64<double> ConvertToDoubleScalar(Vector64<ulong> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToDoubleUpper_v128f32")]
            public static extern Vector128<double> ConvertToDoubleUpper(Vector128<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundAwayFromZero_v128f64")]
            public static extern Vector128<long> ConvertToInt64RoundAwayFromZero(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundAwayFromZeroScalar_v64f64")]
            public static extern Vector64<long> ConvertToInt64RoundAwayFromZeroScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToEvenScalar_v64f64")]
            public static extern Vector64<long> ConvertToInt64RoundToEvenScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToNegativeInfinity_v128f64")]
            public static extern Vector128<long> ConvertToInt64RoundToNegativeInfinity(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToNegativeInfinityScalar_v64f64")]
            public static extern Vector64<long> ConvertToInt64RoundToNegativeInfinityScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToPositiveInfinity_v128f64")]
            public static extern Vector128<long> ConvertToInt64RoundToPositiveInfinity(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToPositiveInfinityScalar_v64f64")]
            public static extern Vector64<long> ConvertToInt64RoundToPositiveInfinityScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToZeroScalar_v64f64")]
            public static extern Vector64<long> ConvertToInt64RoundToZeroScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToSingleLower_v128f64")]
            public static extern Vector64<float> ConvertToSingleLower(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToSingleRoundToOddLower_v128f64")]
            public static extern Vector64<float> ConvertToSingleRoundToOddLower(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToSingleRoundToOddUpper_v64f32_v128f64")]
            public static extern Vector128<float> ConvertToSingleRoundToOddUpper(Vector64<float> lower, Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToSingleUpper_v64f32_v128f64")]
            public static extern Vector128<float> ConvertToSingleUpper(Vector64<float> lower, Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundAwayFromZero_v128f64")]
            public static extern Vector128<ulong> ConvertToUInt64RoundAwayFromZero(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundAwayFromZeroScalar_v64f64")]
            public static extern Vector64<ulong> ConvertToUInt64RoundAwayFromZeroScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToEven_v128f64")]
            public static extern Vector128<ulong> ConvertToUInt64RoundToEven(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToEvenScalar_v64f64")]
            public static extern Vector64<ulong> ConvertToUInt64RoundToEvenScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToNegativeInfinity_v128f64")]
            public static extern Vector128<ulong> ConvertToUInt64RoundToNegativeInfinity(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToNegativeInfinityScalar_v64f64")]
            public static extern Vector64<ulong> ConvertToUInt64RoundToNegativeInfinityScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToPositiveInfinity_v128f64")]
            public static extern Vector128<ulong> ConvertToUInt64RoundToPositiveInfinity(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToPositiveInfinityScalar_v64f64")]
            public static extern Vector64<ulong> ConvertToUInt64RoundToPositiveInfinityScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToZeroScalar_v64f64")]
            public static extern Vector64<ulong> ConvertToUInt64RoundToZeroScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Divide_v64f32_v64f32")]
            public static extern Vector64<float> Divide(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_DuplicateSelectedScalarToVector128_v128f64_u8")]
            public static extern Vector128<double> DuplicateSelectedScalarToVector128(Vector128<double> value, [ConstantExpected] byte index);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_DuplicateSelectedScalarToVector128_v128i64_u8")]
            public static extern Vector128<long> DuplicateSelectedScalarToVector128(Vector128<long> value, [ConstantExpected] byte index);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_DuplicateSelectedScalarToVector128_v128u64_u8")]
            public static extern Vector128<ulong> DuplicateSelectedScalarToVector128(Vector128<ulong> value, [ConstantExpected] byte index);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateScalar_v64i16")]
            public static extern Vector64<sbyte> ExtractNarrowingSaturateScalar(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateScalar_v64i32")]
            public static extern Vector64<short> ExtractNarrowingSaturateScalar(Vector64<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateScalar_v64i64")]
            public static extern Vector64<int> ExtractNarrowingSaturateScalar(Vector64<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateScalar_v64u16")]
            public static extern Vector64<byte> ExtractNarrowingSaturateScalar(Vector64<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateScalar_v64u32")]
            public static extern Vector64<ushort> ExtractNarrowingSaturateScalar(Vector64<uint> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateScalar_v64u64")]
            public static extern Vector64<uint> ExtractNarrowingSaturateScalar(Vector64<ulong> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateUnsignedScalar_v64i16")]
            public static extern Vector64<byte> ExtractNarrowingSaturateUnsignedScalar(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateUnsignedScalar_v64i32")]
            public static extern Vector64<ushort> ExtractNarrowingSaturateUnsignedScalar(Vector64<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ExtractNarrowingSaturateUnsignedScalar_v64i64")]
            public static extern Vector64<uint> ExtractNarrowingSaturateUnsignedScalar(Vector64<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddByScalar_v128f64_v128f64_v64f64")]
            public static extern Vector128<double> FusedMultiplyAddByScalar(Vector128<double> addend, Vector128<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddByScalar_v128f32_v128f32_v64f32")]
            public static extern Vector128<float> FusedMultiplyAddByScalar(Vector128<float> addend, Vector128<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddByScalar_v64f32_v64f32_v64f32")]
            public static extern Vector64<float> FusedMultiplyAddByScalar(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddBySelectedScalar_v128f64_v128f64_v128f64_u8")]
            public static extern Vector128<double> FusedMultiplyAddBySelectedScalar(Vector128<double> addend, Vector128<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddBySelectedScalar_v128f32_v128f32_v128f32_u8")]
            public static extern Vector128<float> FusedMultiplyAddBySelectedScalar(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddBySelectedScalar_v128f32_v128f32_v64f32_u8")]
            public static extern Vector128<float> FusedMultiplyAddBySelectedScalar(Vector128<float> addend, Vector128<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddBySelectedScalar_v64f32_v64f32_v128f32_u8")]
            public static extern Vector64<float> FusedMultiplyAddBySelectedScalar(Vector64<float> addend, Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddBySelectedScalar_v64f32_v64f32_v64f32_u8")]
            public static extern Vector64<float> FusedMultiplyAddBySelectedScalar(Vector64<float> addend, Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddScalarBySelectedScalar_v64f64_v64f64_v128f64_u8")]
            public static extern Vector64<double> FusedMultiplyAddScalarBySelectedScalar(Vector64<double> addend, Vector64<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddScalarBySelectedScalar_v64f32_v64f32_v128f32_u8")]
            public static extern Vector64<float> FusedMultiplyAddScalarBySelectedScalar(Vector64<float> addend, Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAddScalarBySelectedScalar_v64f32_v64f32_v64f32_u8")]
            public static extern Vector64<float> FusedMultiplyAddScalarBySelectedScalar(Vector64<float> addend, Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractByScalar_v128f64_v128f64_v64f64")]
            public static extern Vector128<double> FusedMultiplySubtractByScalar(Vector128<double> minuend, Vector128<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractByScalar_v128f32_v128f32_v64f32")]
            public static extern Vector128<float> FusedMultiplySubtractByScalar(Vector128<float> minuend, Vector128<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractByScalar_v64f32_v64f32_v64f32")]
            public static extern Vector64<float> FusedMultiplySubtractByScalar(Vector64<float> minuend, Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractBySelectedScalar_v128f64_v128f64_v128f64_u8")]
            public static extern Vector128<double> FusedMultiplySubtractBySelectedScalar(Vector128<double> minuend, Vector128<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractBySelectedScalar_v128f32_v128f32_v128f32_u8")]
            public static extern Vector128<float> FusedMultiplySubtractBySelectedScalar(Vector128<float> minuend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractBySelectedScalar_v128f32_v128f32_v64f32_u8")]
            public static extern Vector128<float> FusedMultiplySubtractBySelectedScalar(Vector128<float> minuend, Vector128<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractBySelectedScalar_v64f32_v64f32_v128f32_u8")]
            public static extern Vector64<float> FusedMultiplySubtractBySelectedScalar(Vector64<float> minuend, Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractBySelectedScalar_v64f32_v64f32_v64f32_u8")]
            public static extern Vector64<float> FusedMultiplySubtractBySelectedScalar(Vector64<float> minuend, Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractScalarBySelectedScalar_v64f64_v64f64_v128f64_u8")]
            public static extern Vector64<double> FusedMultiplySubtractScalarBySelectedScalar(Vector64<double> minuend, Vector64<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractScalarBySelectedScalar_v64f32_v64f32_v128f32_u8")]
            public static extern Vector64<float> FusedMultiplySubtractScalarBySelectedScalar(Vector64<float> minuend, Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtractScalarBySelectedScalar_v64f32_v64f32_v64f32_u8")]
            public static extern Vector64<float> FusedMultiplySubtractScalarBySelectedScalar(Vector64<float> minuend, Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128u8_u8_v128u8_u8")]
            public static extern Vector128<byte> InsertSelectedScalar(Vector128<byte> result, [ConstantExpected] byte resultIndex, Vector128<byte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128u8_u8_v64u8_u8")]
            public static extern Vector128<byte> InsertSelectedScalar(Vector128<byte> result, [ConstantExpected] byte resultIndex, Vector64<byte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128f64_u8_v128f64_u8")]
            public static extern Vector128<double> InsertSelectedScalar(Vector128<double> result, [ConstantExpected] byte resultIndex, Vector128<double> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128i16_u8_v128i16_u8")]
            public static extern Vector128<short> InsertSelectedScalar(Vector128<short> result, [ConstantExpected] byte resultIndex, Vector128<short> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128i16_u8_v64i16_u8")]
            public static extern Vector128<short> InsertSelectedScalar(Vector128<short> result, [ConstantExpected] byte resultIndex, Vector64<short> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128i32_u8_v128i32_u8")]
            public static extern Vector128<int> InsertSelectedScalar(Vector128<int> result, [ConstantExpected] byte resultIndex, Vector128<int> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128i32_u8_v64i32_u8")]
            public static extern Vector128<int> InsertSelectedScalar(Vector128<int> result, [ConstantExpected] byte resultIndex, Vector64<int> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128i64_u8_v128i64_u8")]
            public static extern Vector128<long> InsertSelectedScalar(Vector128<long> result, [ConstantExpected] byte resultIndex, Vector128<long> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128i8_u8_v128i8_u8")]
            public static extern Vector128<sbyte> InsertSelectedScalar(Vector128<sbyte> result, [ConstantExpected] byte resultIndex, Vector128<sbyte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128i8_u8_v64i8_u8")]
            public static extern Vector128<sbyte> InsertSelectedScalar(Vector128<sbyte> result, [ConstantExpected] byte resultIndex, Vector64<sbyte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128f32_u8_v128f32_u8")]
            public static extern Vector128<float> InsertSelectedScalar(Vector128<float> result, [ConstantExpected] byte resultIndex, Vector128<float> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128f32_u8_v64f32_u8")]
            public static extern Vector128<float> InsertSelectedScalar(Vector128<float> result, [ConstantExpected] byte resultIndex, Vector64<float> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128u16_u8_v128u16_u8")]
            public static extern Vector128<ushort> InsertSelectedScalar(Vector128<ushort> result, [ConstantExpected] byte resultIndex, Vector128<ushort> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128u16_u8_v64u16_u8")]
            public static extern Vector128<ushort> InsertSelectedScalar(Vector128<ushort> result, [ConstantExpected] byte resultIndex, Vector64<ushort> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128u32_u8_v128u32_u8")]
            public static extern Vector128<uint> InsertSelectedScalar(Vector128<uint> result, [ConstantExpected] byte resultIndex, Vector128<uint> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128u32_u8_v64u32_u8")]
            public static extern Vector128<uint> InsertSelectedScalar(Vector128<uint> result, [ConstantExpected] byte resultIndex, Vector64<uint> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v128u64_u8_v128u64_u8")]
            public static extern Vector128<ulong> InsertSelectedScalar(Vector128<ulong> result, [ConstantExpected] byte resultIndex, Vector128<ulong> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64u8_u8_v128u8_u8")]
            public static extern Vector64<byte> InsertSelectedScalar(Vector64<byte> result, [ConstantExpected] byte resultIndex, Vector128<byte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64u8_u8_v64u8_u8")]
            public static extern Vector64<byte> InsertSelectedScalar(Vector64<byte> result, [ConstantExpected] byte resultIndex, Vector64<byte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64i16_u8_v128i16_u8")]
            public static extern Vector64<short> InsertSelectedScalar(Vector64<short> result, [ConstantExpected] byte resultIndex, Vector128<short> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64i16_u8_v64i16_u8")]
            public static extern Vector64<short> InsertSelectedScalar(Vector64<short> result, [ConstantExpected] byte resultIndex, Vector64<short> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64i32_u8_v128i32_u8")]
            public static extern Vector64<int> InsertSelectedScalar(Vector64<int> result, [ConstantExpected] byte resultIndex, Vector128<int> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64i32_u8_v64i32_u8")]
            public static extern Vector64<int> InsertSelectedScalar(Vector64<int> result, [ConstantExpected] byte resultIndex, Vector64<int> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64i8_u8_v128i8_u8")]
            public static extern Vector64<sbyte> InsertSelectedScalar(Vector64<sbyte> result, [ConstantExpected] byte resultIndex, Vector128<sbyte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64i8_u8_v64i8_u8")]
            public static extern Vector64<sbyte> InsertSelectedScalar(Vector64<sbyte> result, [ConstantExpected] byte resultIndex, Vector64<sbyte> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64f32_u8_v128f32_u8")]
            public static extern Vector64<float> InsertSelectedScalar(Vector64<float> result, [ConstantExpected] byte resultIndex, Vector128<float> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64f32_u8_v64f32_u8")]
            public static extern Vector64<float> InsertSelectedScalar(Vector64<float> result, [ConstantExpected] byte resultIndex, Vector64<float> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64u16_u8_v128u16_u8")]
            public static extern Vector64<ushort> InsertSelectedScalar(Vector64<ushort> result, [ConstantExpected] byte resultIndex, Vector128<ushort> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64u16_u8_v64u16_u8")]
            public static extern Vector64<ushort> InsertSelectedScalar(Vector64<ushort> result, [ConstantExpected] byte resultIndex, Vector64<ushort> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64u32_u8_v128u32_u8")]
            public static extern Vector64<uint> InsertSelectedScalar(Vector64<uint> result, [ConstantExpected] byte resultIndex, Vector128<uint> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_InsertSelectedScalar_v64u32_u8_v64u32_u8")]
            public static extern Vector64<uint> InsertSelectedScalar(Vector64<uint> result, [ConstantExpected] byte resultIndex, Vector64<uint> value, [ConstantExpected] byte valueIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v128u8")]
            public static extern Vector64<byte> MaxAcross(Vector128<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v128i16")]
            public static extern Vector64<short> MaxAcross(Vector128<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v128i32")]
            public static extern Vector64<int> MaxAcross(Vector128<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v128i8")]
            public static extern Vector64<sbyte> MaxAcross(Vector128<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v128f32")]
            public static extern Vector64<float> MaxAcross(Vector128<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v128u16")]
            public static extern Vector64<ushort> MaxAcross(Vector128<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v128u32")]
            public static extern Vector64<uint> MaxAcross(Vector128<uint> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v64u8")]
            public static extern Vector64<byte> MaxAcross(Vector64<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v64i16")]
            public static extern Vector64<short> MaxAcross(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v64i8")]
            public static extern Vector64<sbyte> MaxAcross(Vector64<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxAcross_v64u16")]
            public static extern Vector64<ushort> MaxAcross(Vector64<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxNumberAcross_v128f32")]
            public static extern Vector64<float> MaxNumberAcross(Vector128<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxNumberPairwise_v128f64_v128f64")]
            public static extern Vector128<double> MaxNumberPairwise(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxNumberPairwise_v128f32_v128f32")]
            public static extern Vector128<float> MaxNumberPairwise(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxNumberPairwise_v64f32_v64f32")]
            public static extern Vector64<float> MaxNumberPairwise(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxNumberPairwiseScalar_v128f64")]
            public static extern Vector64<double> MaxNumberPairwiseScalar(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxNumberPairwiseScalar_v64f32")]
            public static extern Vector64<float> MaxNumberPairwiseScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwiseScalar_v128f64")]
            public static extern Vector64<double> MaxPairwiseScalar(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwiseScalar_v64f32")]
            public static extern Vector64<float> MaxPairwiseScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxScalar_v64f64_v64f64")]
            public static extern Vector64<double> MaxScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxScalar_v64f32_v64f32")]
            public static extern Vector64<float> MaxScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v128u8")]
            public static extern Vector64<byte> MinAcross(Vector128<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v128i16")]
            public static extern Vector64<short> MinAcross(Vector128<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v128i32")]
            public static extern Vector64<int> MinAcross(Vector128<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v128i8")]
            public static extern Vector64<sbyte> MinAcross(Vector128<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v128f32")]
            public static extern Vector64<float> MinAcross(Vector128<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v128u16")]
            public static extern Vector64<ushort> MinAcross(Vector128<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v128u32")]
            public static extern Vector64<uint> MinAcross(Vector128<uint> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v64u8")]
            public static extern Vector64<byte> MinAcross(Vector64<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v64i16")]
            public static extern Vector64<short> MinAcross(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v64i8")]
            public static extern Vector64<sbyte> MinAcross(Vector64<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinAcross_v64u16")]
            public static extern Vector64<ushort> MinAcross(Vector64<ushort> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinNumberAcross_v128f32")]
            public static extern Vector64<float> MinNumberAcross(Vector128<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinNumberPairwise_v128f64_v128f64")]
            public static extern Vector128<double> MinNumberPairwise(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinNumberPairwise_v128f32_v128f32")]
            public static extern Vector128<float> MinNumberPairwise(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinNumberPairwise_v64f32_v64f32")]
            public static extern Vector64<float> MinNumberPairwise(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinNumberPairwiseScalar_v128f64")]
            public static extern Vector64<double> MinNumberPairwiseScalar(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinNumberPairwiseScalar_v64f32")]
            public static extern Vector64<float> MinNumberPairwiseScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwiseScalar_v128f64")]
            public static extern Vector64<double> MinPairwiseScalar(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwiseScalar_v64f32")]
            public static extern Vector64<float> MinPairwiseScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinScalar_v64f64_v64f64")]
            public static extern Vector64<double> MinScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinScalar_v64f32_v64f32")]
            public static extern Vector64<float> MinScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyByScalar_v128f64_v64f64")]
            public static extern Vector128<double> MultiplyByScalar(Vector128<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyBySelectedScalar_v128f64_v128f64_u8")]
            public static extern Vector128<double> MultiplyBySelectedScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingSaturateHighScalar_v64i16_v64i16")]
            public static extern Vector64<short> MultiplyDoublingSaturateHighScalar(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingSaturateHighScalar_v64i32_v64i32")]
            public static extern Vector64<int> MultiplyDoublingSaturateHighScalar(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingScalarBySelectedScalarSaturateHigh_v64i16_v128i16_u8")]
            public static extern Vector64<short> MultiplyDoublingScalarBySelectedScalarSaturateHigh(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingScalarBySelectedScalarSaturateHigh_v64i16_v64i16_u8")]
            public static extern Vector64<short> MultiplyDoublingScalarBySelectedScalarSaturateHigh(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingScalarBySelectedScalarSaturateHigh_v64i32_v128i32_u8")]
            public static extern Vector64<int> MultiplyDoublingScalarBySelectedScalarSaturateHigh(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingScalarBySelectedScalarSaturateHigh_v64i32_v64i32_u8")]
            public static extern Vector64<int> MultiplyDoublingScalarBySelectedScalarSaturateHigh(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningAndAddSaturateScalar_v64i32_v64i16_v64i16")]
            public static extern Vector64<int> MultiplyDoublingWideningAndAddSaturateScalar(Vector64<int> addend, Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningAndAddSaturateScalar_v64i64_v64i32_v64i32")]
            public static extern Vector64<long> MultiplyDoublingWideningAndAddSaturateScalar(Vector64<long> addend, Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningAndSubtractSaturateScalar_v64i32_v64i16_v64i16")]
            public static extern Vector64<int> MultiplyDoublingWideningAndSubtractSaturateScalar(Vector64<int> minuend, Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningAndSubtractSaturateScalar_v64i64_v64i32_v64i32")]
            public static extern Vector64<long> MultiplyDoublingWideningAndSubtractSaturateScalar(Vector64<long> minuend, Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningSaturateScalar_v64i16_v64i16")]
            public static extern Vector64<int> MultiplyDoublingWideningSaturateScalar(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningSaturateScalar_v64i32_v64i32")]
            public static extern Vector64<long> MultiplyDoublingWideningSaturateScalar(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningSaturateScalarBySelectedScalar_v64i16_v128i16_u8")]
            public static extern Vector64<int> MultiplyDoublingWideningSaturateScalarBySelectedScalar(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningSaturateScalarBySelectedScalar_v64i16_v64i16_u8")]
            public static extern Vector64<int> MultiplyDoublingWideningSaturateScalarBySelectedScalar(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningSaturateScalarBySelectedScalar_v64i32_v128i32_u8")]
            public static extern Vector64<long> MultiplyDoublingWideningSaturateScalarBySelectedScalar(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningSaturateScalarBySelectedScalar_v64i32_v64i32_u8")]
            public static extern Vector64<long> MultiplyDoublingWideningSaturateScalarBySelectedScalar(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate_v64i32_v64i16_v128i16_u8")]
            public static extern Vector64<int> MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate(Vector64<int> addend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate_v64i32_v64i16_v64i16_u8")]
            public static extern Vector64<int> MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate(Vector64<int> addend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate_v64i64_v64i32_v128i32_u8")]
            public static extern Vector64<long> MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate(Vector64<long> addend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate_v64i64_v64i32_v64i32_u8")]
            public static extern Vector64<long> MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate(Vector64<long> addend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate_v64i32_v64i16_v128i16_u8")]
            public static extern Vector64<int> MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate(Vector64<int> minuend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate_v64i32_v64i16_v64i16_u8")]
            public static extern Vector64<int> MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate(Vector64<int> minuend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate_v64i64_v64i32_v128i32_u8")]
            public static extern Vector64<long> MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate(Vector64<long> minuend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate_v64i64_v64i32_v64i32_u8")]
            public static extern Vector64<long> MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate(Vector64<long> minuend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtended_v128f64_v128f64")]
            public static extern Vector128<double> MultiplyExtended(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtended_v128f32_v128f32")]
            public static extern Vector128<float> MultiplyExtended(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtended_v64f32_v64f32")]
            public static extern Vector64<float> MultiplyExtended(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedByScalar_v128f64_v64f64")]
            public static extern Vector128<double> MultiplyExtendedByScalar(Vector128<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedBySelectedScalar_v128f64_v128f64_u8")]
            public static extern Vector128<double> MultiplyExtendedBySelectedScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedBySelectedScalar_v128f32_v128f32_u8")]
            public static extern Vector128<float> MultiplyExtendedBySelectedScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedBySelectedScalar_v128f32_v64f32_u8")]
            public static extern Vector128<float> MultiplyExtendedBySelectedScalar(Vector128<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedBySelectedScalar_v64f32_v128f32_u8")]
            public static extern Vector64<float> MultiplyExtendedBySelectedScalar(Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedBySelectedScalar_v64f32_v64f32_u8")]
            public static extern Vector64<float> MultiplyExtendedBySelectedScalar(Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedScalar_v64f64_v64f64")]
            public static extern Vector64<double> MultiplyExtendedScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedScalar_v64f32_v64f32")]
            public static extern Vector64<float> MultiplyExtendedScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedScalarBySelectedScalar_v64f64_v128f64_u8")]
            public static extern Vector64<double> MultiplyExtendedScalarBySelectedScalar(Vector64<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedScalarBySelectedScalar_v64f32_v128f32_u8")]
            public static extern Vector64<float> MultiplyExtendedScalarBySelectedScalar(Vector64<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyExtendedScalarBySelectedScalar_v64f32_v64f32_u8")]
            public static extern Vector64<float> MultiplyExtendedScalarBySelectedScalar(Vector64<float> left, Vector64<float> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyRoundedDoublingSaturateHighScalar_v64i16_v64i16")]
            public static extern Vector64<short> MultiplyRoundedDoublingSaturateHighScalar(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyRoundedDoublingSaturateHighScalar_v64i32_v64i32")]
            public static extern Vector64<int> MultiplyRoundedDoublingSaturateHighScalar(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh_v64i16_v128i16_u8")]
            public static extern Vector64<short> MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh(Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh_v64i16_v64i16_u8")]
            public static extern Vector64<short> MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh(Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh_v64i32_v128i32_u8")]
            public static extern Vector64<int> MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh(Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh_v64i32_v64i32_u8")]
            public static extern Vector64<int> MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh(Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MultiplyScalarBySelectedScalar_v64f64_v128f64_u8")]
            public static extern Vector64<double> MultiplyScalarBySelectedScalar(Vector64<double> left, Vector128<double> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_NegateSaturate_v128i64")]
            public static extern Vector128<long> NegateSaturate(Vector128<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_NegateSaturateScalar_v64i16")]
            public static extern Vector64<short> NegateSaturateScalar(Vector64<short> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_NegateSaturateScalar_v64i32")]
            public static extern Vector64<int> NegateSaturateScalar(Vector64<int> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_NegateSaturateScalar_v64i64")]
            public static extern Vector64<long> NegateSaturateScalar(Vector64<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_NegateSaturateScalar_v64i8")]
            public static extern Vector64<sbyte> NegateSaturateScalar(Vector64<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_NegateScalar_v64i64")]
            public static extern Vector64<long> NegateScalar(Vector64<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalEstimateScalar_v64f64")]
            public static extern Vector64<double> ReciprocalEstimateScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalEstimateScalar_v64f32")]
            public static extern Vector64<float> ReciprocalEstimateScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalExponentScalar_v64f64")]
            public static extern Vector64<double> ReciprocalExponentScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalExponentScalar_v64f32")]
            public static extern Vector64<float> ReciprocalExponentScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalSquareRootEstimateScalar_v64f64")]
            public static extern Vector64<double> ReciprocalSquareRootEstimateScalar(Vector64<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalSquareRootEstimateScalar_v64f32")]
            public static extern Vector64<float> ReciprocalSquareRootEstimateScalar(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalSquareRootStepScalar_v64f64_v64f64")]
            public static extern Vector64<double> ReciprocalSquareRootStepScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalSquareRootStepScalar_v64f32_v64f32")]
            public static extern Vector64<float> ReciprocalSquareRootStepScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalStepScalar_v64f64_v64f64")]
            public static extern Vector64<double> ReciprocalStepScalar(Vector64<double> left, Vector64<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalStepScalar_v64f32_v64f32")]
            public static extern Vector64<float> ReciprocalStepScalar(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReverseElementBits_v64u8")]
            public static extern Vector64<byte> ReverseElementBits(Vector64<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReverseElementBits_v64i8")]
            public static extern Vector64<sbyte> ReverseElementBits(Vector64<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftArithmeticRoundedSaturateScalar_v64i16_v64i16")]
            public static extern Vector64<short> ShiftArithmeticRoundedSaturateScalar(Vector64<short> value, Vector64<short> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftArithmeticRoundedSaturateScalar_v64i32_v64i32")]
            public static extern Vector64<int> ShiftArithmeticRoundedSaturateScalar(Vector64<int> value, Vector64<int> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftArithmeticRoundedSaturateScalar_v64i8_v64i8")]
            public static extern Vector64<sbyte> ShiftArithmeticRoundedSaturateScalar(Vector64<sbyte> value, Vector64<sbyte> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftArithmeticSaturateScalar_v64i16_v64i16")]
            public static extern Vector64<short> ShiftArithmeticSaturateScalar(Vector64<short> value, Vector64<short> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftArithmeticSaturateScalar_v64i32_v64i32")]
            public static extern Vector64<int> ShiftArithmeticSaturateScalar(Vector64<int> value, Vector64<int> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftArithmeticSaturateScalar_v64i8_v64i8")]
            public static extern Vector64<sbyte> ShiftArithmeticSaturateScalar(Vector64<sbyte> value, Vector64<sbyte> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateScalar_v64u8_u8")]
            public static extern Vector64<byte> ShiftLeftLogicalSaturateScalar(Vector64<byte> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateScalar_v64i16_u8")]
            public static extern Vector64<short> ShiftLeftLogicalSaturateScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateScalar_v64i32_u8")]
            public static extern Vector64<int> ShiftLeftLogicalSaturateScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateScalar_v64i8_u8")]
            public static extern Vector64<sbyte> ShiftLeftLogicalSaturateScalar(Vector64<sbyte> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateScalar_v64u16_u8")]
            public static extern Vector64<ushort> ShiftLeftLogicalSaturateScalar(Vector64<ushort> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateScalar_v64u32_u8")]
            public static extern Vector64<uint> ShiftLeftLogicalSaturateScalar(Vector64<uint> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateUnsignedScalar_v64i16_u8")]
            public static extern Vector64<ushort> ShiftLeftLogicalSaturateUnsignedScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateUnsignedScalar_v64i32_u8")]
            public static extern Vector64<uint> ShiftLeftLogicalSaturateUnsignedScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLeftLogicalSaturateUnsignedScalar_v64i8_u8")]
            public static extern Vector64<byte> ShiftLeftLogicalSaturateUnsignedScalar(Vector64<sbyte> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalRoundedSaturateScalar_v64u8_v64i8")]
            public static extern Vector64<byte> ShiftLogicalRoundedSaturateScalar(Vector64<byte> value, Vector64<sbyte> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalRoundedSaturateScalar_v64i16_v64i16")]
            public static extern Vector64<short> ShiftLogicalRoundedSaturateScalar(Vector64<short> value, Vector64<short> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalRoundedSaturateScalar_v64i32_v64i32")]
            public static extern Vector64<int> ShiftLogicalRoundedSaturateScalar(Vector64<int> value, Vector64<int> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalRoundedSaturateScalar_v64i8_v64i8")]
            public static extern Vector64<sbyte> ShiftLogicalRoundedSaturateScalar(Vector64<sbyte> value, Vector64<sbyte> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalRoundedSaturateScalar_v64u16_v64i16")]
            public static extern Vector64<ushort> ShiftLogicalRoundedSaturateScalar(Vector64<ushort> value, Vector64<short> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalRoundedSaturateScalar_v64u32_v64i32")]
            public static extern Vector64<uint> ShiftLogicalRoundedSaturateScalar(Vector64<uint> value, Vector64<int> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalSaturateScalar_v64u8_v64i8")]
            public static extern Vector64<byte> ShiftLogicalSaturateScalar(Vector64<byte> value, Vector64<sbyte> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalSaturateScalar_v64i16_v64i16")]
            public static extern Vector64<short> ShiftLogicalSaturateScalar(Vector64<short> value, Vector64<short> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalSaturateScalar_v64i32_v64i32")]
            public static extern Vector64<int> ShiftLogicalSaturateScalar(Vector64<int> value, Vector64<int> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalSaturateScalar_v64i8_v64i8")]
            public static extern Vector64<sbyte> ShiftLogicalSaturateScalar(Vector64<sbyte> value, Vector64<sbyte> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalSaturateScalar_v64u16_v64i16")]
            public static extern Vector64<ushort> ShiftLogicalSaturateScalar(Vector64<ushort> value, Vector64<short> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftLogicalSaturateScalar_v64u32_v64i32")]
            public static extern Vector64<uint> ShiftLogicalSaturateScalar(Vector64<uint> value, Vector64<int> count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticNarrowingSaturateScalar_v64i16_u8")]
            public static extern Vector64<sbyte> ShiftRightArithmeticNarrowingSaturateScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticNarrowingSaturateScalar_v64i32_u8")]
            public static extern Vector64<short> ShiftRightArithmeticNarrowingSaturateScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticNarrowingSaturateScalar_v64i64_u8")]
            public static extern Vector64<int> ShiftRightArithmeticNarrowingSaturateScalar(Vector64<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticNarrowingSaturateUnsignedScalar_v64i16_u8")]
            public static extern Vector64<byte> ShiftRightArithmeticNarrowingSaturateUnsignedScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticNarrowingSaturateUnsignedScalar_v64i32_u8")]
            public static extern Vector64<ushort> ShiftRightArithmeticNarrowingSaturateUnsignedScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticNarrowingSaturateUnsignedScalar_v64i64_u8")]
            public static extern Vector64<uint> ShiftRightArithmeticNarrowingSaturateUnsignedScalar(Vector64<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticRoundedNarrowingSaturateScalar_v64i16_u8")]
            public static extern Vector64<sbyte> ShiftRightArithmeticRoundedNarrowingSaturateScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticRoundedNarrowingSaturateScalar_v64i32_u8")]
            public static extern Vector64<short> ShiftRightArithmeticRoundedNarrowingSaturateScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticRoundedNarrowingSaturateScalar_v64i64_u8")]
            public static extern Vector64<int> ShiftRightArithmeticRoundedNarrowingSaturateScalar(Vector64<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedScalar_v64i16_u8")]
            public static extern Vector64<byte> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedScalar_v64i32_u8")]
            public static extern Vector64<ushort> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedScalar_v64i64_u8")]
            public static extern Vector64<uint> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedScalar(Vector64<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalNarrowingSaturateScalar_v64i16_u8")]
            public static extern Vector64<sbyte> ShiftRightLogicalNarrowingSaturateScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalNarrowingSaturateScalar_v64i32_u8")]
            public static extern Vector64<short> ShiftRightLogicalNarrowingSaturateScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalNarrowingSaturateScalar_v64i64_u8")]
            public static extern Vector64<int> ShiftRightLogicalNarrowingSaturateScalar(Vector64<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalNarrowingSaturateScalar_v64u16_u8")]
            public static extern Vector64<byte> ShiftRightLogicalNarrowingSaturateScalar(Vector64<ushort> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalNarrowingSaturateScalar_v64u32_u8")]
            public static extern Vector64<ushort> ShiftRightLogicalNarrowingSaturateScalar(Vector64<uint> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalNarrowingSaturateScalar_v64u64_u8")]
            public static extern Vector64<uint> ShiftRightLogicalNarrowingSaturateScalar(Vector64<ulong> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalRoundedNarrowingSaturateScalar_v64i16_u8")]
            public static extern Vector64<sbyte> ShiftRightLogicalRoundedNarrowingSaturateScalar(Vector64<short> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalRoundedNarrowingSaturateScalar_v64i32_u8")]
            public static extern Vector64<short> ShiftRightLogicalRoundedNarrowingSaturateScalar(Vector64<int> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalRoundedNarrowingSaturateScalar_v64i64_u8")]
            public static extern Vector64<int> ShiftRightLogicalRoundedNarrowingSaturateScalar(Vector64<long> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalRoundedNarrowingSaturateScalar_v64u16_u8")]
            public static extern Vector64<byte> ShiftRightLogicalRoundedNarrowingSaturateScalar(Vector64<ushort> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalRoundedNarrowingSaturateScalar_v64u32_u8")]
            public static extern Vector64<ushort> ShiftRightLogicalRoundedNarrowingSaturateScalar(Vector64<uint> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ShiftRightLogicalRoundedNarrowingSaturateScalar_v64u64_u8")]
            public static extern Vector64<uint> ShiftRightLogicalRoundedNarrowingSaturateScalar(Vector64<ulong> value, [ConstantExpected] byte count);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Sqrt_v64f32")]
            public static extern Vector64<float> Sqrt(Vector64<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_SubtractSaturateScalar_v64u8_v64u8")]
            public static extern Vector64<byte> SubtractSaturateScalar(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_SubtractSaturateScalar_v64i16_v64i16")]
            public static extern Vector64<short> SubtractSaturateScalar(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_SubtractSaturateScalar_v64i32_v64i32")]
            public static extern Vector64<int> SubtractSaturateScalar(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_SubtractSaturateScalar_v64i8_v64i8")]
            public static extern Vector64<sbyte> SubtractSaturateScalar(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_SubtractSaturateScalar_v64u16_v64u16")]
            public static extern Vector64<ushort> SubtractSaturateScalar(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_SubtractSaturateScalar_v64u32_v64u32")]
            public static extern Vector64<uint> SubtractSaturateScalar(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v64u8_v64u8")]
            public static extern Vector64<byte> TransposeEven(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v64i16_v64i16")]
            public static extern Vector64<short> TransposeEven(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v64i32_v64i32")]
            public static extern Vector64<int> TransposeEven(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v64i8_v64i8")]
            public static extern Vector64<sbyte> TransposeEven(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v64f32_v64f32")]
            public static extern Vector64<float> TransposeEven(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v64u16_v64u16")]
            public static extern Vector64<ushort> TransposeEven(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v64u32_v64u32")]
            public static extern Vector64<uint> TransposeEven(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v64u8_v64u8")]
            public static extern Vector64<byte> TransposeOdd(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v64i16_v64i16")]
            public static extern Vector64<short> TransposeOdd(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v64i32_v64i32")]
            public static extern Vector64<int> TransposeOdd(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v64i8_v64i8")]
            public static extern Vector64<sbyte> TransposeOdd(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v64f32_v64f32")]
            public static extern Vector64<float> TransposeOdd(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v64u16_v64u16")]
            public static extern Vector64<ushort> TransposeOdd(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v64u32_v64u32")]
            public static extern Vector64<uint> TransposeOdd(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v64u8_v64u8")]
            public static extern Vector64<byte> UnzipEven(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v64i16_v64i16")]
            public static extern Vector64<short> UnzipEven(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v64i32_v64i32")]
            public static extern Vector64<int> UnzipEven(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v64i8_v64i8")]
            public static extern Vector64<sbyte> UnzipEven(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v64f32_v64f32")]
            public static extern Vector64<float> UnzipEven(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v64u16_v64u16")]
            public static extern Vector64<ushort> UnzipEven(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v64u32_v64u32")]
            public static extern Vector64<uint> UnzipEven(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v64u8_v64u8")]
            public static extern Vector64<byte> UnzipOdd(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v64i16_v64i16")]
            public static extern Vector64<short> UnzipOdd(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v64i32_v64i32")]
            public static extern Vector64<int> UnzipOdd(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v64i8_v64i8")]
            public static extern Vector64<sbyte> UnzipOdd(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v64f32_v64f32")]
            public static extern Vector64<float> UnzipOdd(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v64u16_v64u16")]
            public static extern Vector64<ushort> UnzipOdd(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v64u32_v64u32")]
            public static extern Vector64<uint> UnzipOdd(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Lookup2_v128u8_v128u8_v128u8")]
            private static extern Vector128<byte> Lookup2(Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Lookup2_v128i8_v128i8_v128i8")]
            private static extern Vector128<sbyte> Lookup2(Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Lookup3_v128u8_v128u8_v128u8_v128u8")]
            private static extern Vector128<byte> Lookup3(Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Lookup3_v128i8_v128i8_v128i8_v128i8")]
            private static extern Vector128<sbyte> Lookup3(Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector128<sbyte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Lookup4_v128u8_v128u8_v128u8_v128u8_v128u8")]
            private static extern Vector128<byte> Lookup4(Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector128<byte> table4, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Lookup4_v128i8_v128i8_v128i8_v128i8_v128i8")]
            private static extern Vector128<sbyte> Lookup4(Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector128<sbyte> table4, Vector128<sbyte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_VectorTableLookupExtension_v128u8_v128u8_v128u8")]
            public static extern Vector128<byte> VectorTableLookupExtension(Vector128<byte> defaultValues, Vector128<byte> table, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_LookupExtension2_v128u8_v128u8_v128u8_v128u8")]
            private static extern Vector128<byte> LookupExtension2(Vector128<byte> defaultValues, Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_LookupExtension3_v128u8_v128u8_v128u8_v128u8_v128u8")]
            private static extern Vector128<byte> LookupExtension3(Vector128<byte> defaultValues, Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_LookupExtension4_v128u8_v128u8_v128u8_v128u8_v128u8_v128u8")]
            private static extern Vector128<byte> LookupExtension4(Vector128<byte> defaultValues, Vector128<byte> table1, Vector128<byte> table2, Vector128<byte> table3, Vector128<byte> table4, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_VectorTableLookupExtension_v128i8_v128i8_v128i8")]
            public static extern Vector128<sbyte> VectorTableLookupExtension(Vector128<sbyte> defaultValues, Vector128<sbyte> table, Vector128<sbyte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_LookupExtension2_v128i8_v128i8_v128i8_v128i8")]
            private static extern Vector128<sbyte> LookupExtension2(Vector128<sbyte> defaultValues, Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_LookupExtension3_v128i8_v128i8_v128i8_v128i8_v128i8")]
            private static extern Vector128<sbyte> LookupExtension3(Vector128<sbyte> defaultValues, Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector128<sbyte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_LookupExtension4_v128i8_v128i8_v128i8_v128i8_v128i8_v128i8")]
            private static extern Vector128<sbyte> LookupExtension4(Vector128<sbyte> defaultValues, Vector128<sbyte> table1, Vector128<sbyte> table2, Vector128<sbyte> table3, Vector128<sbyte> table4, Vector128<sbyte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v64u8_v64u8")]
            public static extern Vector64<byte> ZipHigh(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v64i16_v64i16")]
            public static extern Vector64<short> ZipHigh(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v64i32_v64i32")]
            public static extern Vector64<int> ZipHigh(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v64i8_v64i8")]
            public static extern Vector64<sbyte> ZipHigh(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v64f32_v64f32")]
            public static extern Vector64<float> ZipHigh(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v64u16_v64u16")]
            public static extern Vector64<ushort> ZipHigh(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v64u32_v64u32")]
            public static extern Vector64<uint> ZipHigh(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v64u8_v64u8")]
            public static extern Vector64<byte> ZipLow(Vector64<byte> left, Vector64<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v64i16_v64i16")]
            public static extern Vector64<short> ZipLow(Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v64i32_v64i32")]
            public static extern Vector64<int> ZipLow(Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v64i8_v64i8")]
            public static extern Vector64<sbyte> ZipLow(Vector64<sbyte> left, Vector64<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v64f32_v64f32")]
            public static extern Vector64<float> ZipLow(Vector64<float> left, Vector64<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v64u16_v64u16")]
            public static extern Vector64<ushort> ZipLow(Vector64<ushort> left, Vector64<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v64u32_v64u32")]
            public static extern Vector64<uint> ZipLow(Vector64<uint> left, Vector64<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Add_v128f64_v128f64")]
            public static extern Vector128<double> Add(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Subtract_v128f64_v128f64")]
            public static extern Vector128<double> Subtract(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Multiply_v128f64_v128f64")]
            public static extern Vector128<double> Multiply(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Divide_v128f32_v128f32")]
            public static extern Vector128<float> Divide(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Divide_v128f64_v128f64")]
            public static extern Vector128<double> Divide(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Abs_v128i64")]
            public static extern Vector128<ulong> Abs(Vector128<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Abs_v128f64")]
            public static extern Vector128<double> Abs(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Negate_v128i64")]
            public static extern Vector128<long> Negate(Vector128<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Negate_v128f64")]
            public static extern Vector128<double> Negate(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Min_v128f64_v128f64")]
            public static extern Vector128<double> Min(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Max_v128f64_v128f64")]
            public static extern Vector128<double> Max(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinNumber_v128f64_v128f64")]
            public static extern Vector128<double> MinNumber(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxNumber_v128f64_v128f64")]
            public static extern Vector128<double> MaxNumber(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareEqual_v128i64_v128i64")]
            public static extern Vector128<long> CompareEqual(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareEqual_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareEqual(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareEqual_v128f64_v128f64")]
            public static extern Vector128<double> CompareEqual(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThan_v128i64_v128i64")]
            public static extern Vector128<long> CompareGreaterThan(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThan_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareGreaterThan(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThan_v128f64_v128f64")]
            public static extern Vector128<double> CompareGreaterThan(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanOrEqual_v128i64_v128i64")]
            public static extern Vector128<long> CompareGreaterThanOrEqual(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanOrEqual_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareGreaterThanOrEqual(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareGreaterThanOrEqual_v128f64_v128f64")]
            public static extern Vector128<double> CompareGreaterThanOrEqual(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThan_v128i64_v128i64")]
            public static extern Vector128<long> CompareLessThan(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThan_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareLessThan(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThan_v128f64_v128f64")]
            public static extern Vector128<double> CompareLessThan(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanOrEqual_v128i64_v128i64")]
            public static extern Vector128<long> CompareLessThanOrEqual(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanOrEqual_v128u64_v128u64")]
            public static extern Vector128<ulong> CompareLessThanOrEqual(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_CompareLessThanOrEqual_v128f64_v128f64")]
            public static extern Vector128<double> CompareLessThanOrEqual(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AbsoluteDifference_v128f64_v128f64")]
            public static extern Vector128<double> AbsoluteDifference(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplyAdd_v128f64_v128f64_v128f64")]
            public static extern Vector128<double> FusedMultiplyAdd(Vector128<double> addend, Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_FusedMultiplySubtract_v128f64_v128f64_v128f64")]
            public static extern Vector128<double> FusedMultiplySubtract(Vector128<double> minuend, Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Sqrt_v128f32")]
            public static extern Vector128<float> Sqrt(Vector128<float> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Sqrt_v128f64")]
            public static extern Vector128<double> Sqrt(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalEstimate_v128f64")]
            public static extern Vector128<double> ReciprocalEstimate(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalSquareRootEstimate_v128f64")]
            public static extern Vector128<double> ReciprocalSquareRootEstimate(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalStep_v128f64_v128f64")]
            public static extern Vector128<double> ReciprocalStep(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReciprocalSquareRootStep_v128f64_v128f64")]
            public static extern Vector128<double> ReciprocalSquareRootStep(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_DuplicateToVector128_i64")]
            public static extern Vector128<long> DuplicateToVector128(long value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_DuplicateToVector128_u64")]
            public static extern Vector128<ulong> DuplicateToVector128(ulong value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_DuplicateToVector128_f64")]
            public static extern Vector128<double> DuplicateToVector128(double value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToZero_v128f64")]
            public static extern Vector128<long> ConvertToInt64RoundToZero(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToInt64RoundToEven_v128f64")]
            public static extern Vector128<long> ConvertToInt64RoundToEven(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToUInt64RoundToZero_v128f64")]
            public static extern Vector128<ulong> ConvertToUInt64RoundToZero(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToDouble_v128i64")]
            public static extern Vector128<double> ConvertToDouble(Vector128<long> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ConvertToDouble_v128u64")]
            public static extern Vector128<double> ConvertToDouble(Vector128<ulong> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Floor_v128f64")]
            public static extern Vector128<double> Floor(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_Ceiling_v128f64")]
            public static extern Vector128<double> Ceiling(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_RoundToNearest_v128f64")]
            public static extern Vector128<double> RoundToNearest(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_RoundToZero_v128f64")]
            public static extern Vector128<double> RoundToZero(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_RoundAwayFromZero_v128f64")]
            public static extern Vector128<double> RoundAwayFromZero(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_RoundToNegativeInfinity_v128f64")]
            public static extern Vector128<double> RoundToNegativeInfinity(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_RoundToPositiveInfinity_v128f64")]
            public static extern Vector128<double> RoundToPositiveInfinity(Vector128<double> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128i8_v128i8")]
            public static extern Vector128<sbyte> AddPairwise(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128u8_v128u8")]
            public static extern Vector128<byte> AddPairwise(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128i16_v128i16")]
            public static extern Vector128<short> AddPairwise(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128u16_v128u16")]
            public static extern Vector128<ushort> AddPairwise(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128i32_v128i32")]
            public static extern Vector128<int> AddPairwise(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128u32_v128u32")]
            public static extern Vector128<uint> AddPairwise(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128i64_v128i64")]
            public static extern Vector128<long> AddPairwise(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128u64_v128u64")]
            public static extern Vector128<ulong> AddPairwise(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128f32_v128f32")]
            public static extern Vector128<float> AddPairwise(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_AddPairwise_v128f64_v128f64")]
            public static extern Vector128<double> AddPairwise(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128i8_v128i8")]
            public static extern Vector128<sbyte> MaxPairwise(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128u8_v128u8")]
            public static extern Vector128<byte> MaxPairwise(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128i16_v128i16")]
            public static extern Vector128<short> MaxPairwise(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128u16_v128u16")]
            public static extern Vector128<ushort> MaxPairwise(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128i32_v128i32")]
            public static extern Vector128<int> MaxPairwise(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128u32_v128u32")]
            public static extern Vector128<uint> MaxPairwise(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128f32_v128f32")]
            public static extern Vector128<float> MaxPairwise(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MaxPairwise_v128f64_v128f64")]
            public static extern Vector128<double> MaxPairwise(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128i8_v128i8")]
            public static extern Vector128<sbyte> MinPairwise(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128u8_v128u8")]
            public static extern Vector128<byte> MinPairwise(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128i16_v128i16")]
            public static extern Vector128<short> MinPairwise(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128u16_v128u16")]
            public static extern Vector128<ushort> MinPairwise(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128i32_v128i32")]
            public static extern Vector128<int> MinPairwise(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128u32_v128u32")]
            public static extern Vector128<uint> MinPairwise(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128f32_v128f32")]
            public static extern Vector128<float> MinPairwise(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_MinPairwise_v128f64_v128f64")]
            public static extern Vector128<double> MinPairwise(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128i8_v128i8")]
            public static extern Vector128<sbyte> ZipLow(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128u8_v128u8")]
            public static extern Vector128<byte> ZipLow(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128i16_v128i16")]
            public static extern Vector128<short> ZipLow(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128u16_v128u16")]
            public static extern Vector128<ushort> ZipLow(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128i32_v128i32")]
            public static extern Vector128<int> ZipLow(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128u32_v128u32")]
            public static extern Vector128<uint> ZipLow(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128i64_v128i64")]
            public static extern Vector128<long> ZipLow(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128u64_v128u64")]
            public static extern Vector128<ulong> ZipLow(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128f32_v128f32")]
            public static extern Vector128<float> ZipLow(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipLow_v128f64_v128f64")]
            public static extern Vector128<double> ZipLow(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128i8_v128i8")]
            public static extern Vector128<sbyte> ZipHigh(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128u8_v128u8")]
            public static extern Vector128<byte> ZipHigh(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128i16_v128i16")]
            public static extern Vector128<short> ZipHigh(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128u16_v128u16")]
            public static extern Vector128<ushort> ZipHigh(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128i32_v128i32")]
            public static extern Vector128<int> ZipHigh(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128u32_v128u32")]
            public static extern Vector128<uint> ZipHigh(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128i64_v128i64")]
            public static extern Vector128<long> ZipHigh(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128u64_v128u64")]
            public static extern Vector128<ulong> ZipHigh(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128f32_v128f32")]
            public static extern Vector128<float> ZipHigh(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ZipHigh_v128f64_v128f64")]
            public static extern Vector128<double> ZipHigh(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128i8_v128i8")]
            public static extern Vector128<sbyte> UnzipEven(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128u8_v128u8")]
            public static extern Vector128<byte> UnzipEven(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128i16_v128i16")]
            public static extern Vector128<short> UnzipEven(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128u16_v128u16")]
            public static extern Vector128<ushort> UnzipEven(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128i32_v128i32")]
            public static extern Vector128<int> UnzipEven(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128u32_v128u32")]
            public static extern Vector128<uint> UnzipEven(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128i64_v128i64")]
            public static extern Vector128<long> UnzipEven(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128u64_v128u64")]
            public static extern Vector128<ulong> UnzipEven(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128f32_v128f32")]
            public static extern Vector128<float> UnzipEven(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipEven_v128f64_v128f64")]
            public static extern Vector128<double> UnzipEven(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128i8_v128i8")]
            public static extern Vector128<sbyte> UnzipOdd(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128u8_v128u8")]
            public static extern Vector128<byte> UnzipOdd(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128i16_v128i16")]
            public static extern Vector128<short> UnzipOdd(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128u16_v128u16")]
            public static extern Vector128<ushort> UnzipOdd(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128i32_v128i32")]
            public static extern Vector128<int> UnzipOdd(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128u32_v128u32")]
            public static extern Vector128<uint> UnzipOdd(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128i64_v128i64")]
            public static extern Vector128<long> UnzipOdd(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128u64_v128u64")]
            public static extern Vector128<ulong> UnzipOdd(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128f32_v128f32")]
            public static extern Vector128<float> UnzipOdd(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_UnzipOdd_v128f64_v128f64")]
            public static extern Vector128<double> UnzipOdd(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128i8_v128i8")]
            public static extern Vector128<sbyte> TransposeEven(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128u8_v128u8")]
            public static extern Vector128<byte> TransposeEven(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128i16_v128i16")]
            public static extern Vector128<short> TransposeEven(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128u16_v128u16")]
            public static extern Vector128<ushort> TransposeEven(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128i32_v128i32")]
            public static extern Vector128<int> TransposeEven(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128u32_v128u32")]
            public static extern Vector128<uint> TransposeEven(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128i64_v128i64")]
            public static extern Vector128<long> TransposeEven(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128u64_v128u64")]
            public static extern Vector128<ulong> TransposeEven(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128f32_v128f32")]
            public static extern Vector128<float> TransposeEven(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeEven_v128f64_v128f64")]
            public static extern Vector128<double> TransposeEven(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128i8_v128i8")]
            public static extern Vector128<sbyte> TransposeOdd(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128u8_v128u8")]
            public static extern Vector128<byte> TransposeOdd(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128i16_v128i16")]
            public static extern Vector128<short> TransposeOdd(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128u16_v128u16")]
            public static extern Vector128<ushort> TransposeOdd(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128i32_v128i32")]
            public static extern Vector128<int> TransposeOdd(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128u32_v128u32")]
            public static extern Vector128<uint> TransposeOdd(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128i64_v128i64")]
            public static extern Vector128<long> TransposeOdd(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128u64_v128u64")]
            public static extern Vector128<ulong> TransposeOdd(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128f32_v128f32")]
            public static extern Vector128<float> TransposeOdd(Vector128<float> left, Vector128<float> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_TransposeOdd_v128f64_v128f64")]
            public static extern Vector128<double> TransposeOdd(Vector128<double> left, Vector128<double> right);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReverseElementBits_v128i8")]
            public static extern Vector128<sbyte> ReverseElementBits(Vector128<sbyte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_ReverseElementBits_v128u8")]
            public static extern Vector128<byte> ReverseElementBits(Vector128<byte> value);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_VectorTableLookup_v128u8_v128u8")]
            public static extern Vector128<byte> VectorTableLookup(Vector128<byte> table, Vector128<byte> byteIndexes);

            [CS2X.Native("cs2x_arm_AdvSimd_Arm64_VectorTableLookup_v128i8_v128i8")]
            public static extern Vector128<sbyte> VectorTableLookup(Vector128<sbyte> table, Vector128<sbyte> byteIndexes);

            public static Vector128<byte> VectorTableLookup((Vector128<byte>, Vector128<byte>) table, Vector128<byte> byteIndexes)
            {
                return Lookup2(table.Item1, table.Item2, byteIndexes);
            }

            public static Vector128<sbyte> VectorTableLookup((Vector128<sbyte>, Vector128<sbyte>) table, Vector128<sbyte> byteIndexes)
            {
                return Lookup2(table.Item1, table.Item2, byteIndexes);
            }

            public static Vector128<byte> VectorTableLookup((Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector128<byte> byteIndexes)
            {
                return Lookup3(table.Item1, table.Item2, table.Item3, byteIndexes);
            }

            public static Vector128<sbyte> VectorTableLookup((Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector128<sbyte> byteIndexes)
            {
                return Lookup3(table.Item1, table.Item2, table.Item3, byteIndexes);
            }

            public static Vector128<byte> VectorTableLookup((Vector128<byte>, Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector128<byte> byteIndexes)
            {
                return Lookup4(table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
            }

            public static Vector128<sbyte> VectorTableLookup((Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector128<sbyte> byteIndexes)
            {
                return Lookup4(table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
            }

            public static Vector128<byte> VectorTableLookupExtension(Vector128<byte> defaultValues, (Vector128<byte>, Vector128<byte>) table, Vector128<byte> byteIndexes)
            {
                return LookupExtension2(defaultValues, table.Item1, table.Item2, byteIndexes);
            }

            public static Vector128<byte> VectorTableLookupExtension(Vector128<byte> defaultValues, (Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector128<byte> byteIndexes)
            {
                return LookupExtension3(defaultValues, table.Item1, table.Item2, table.Item3, byteIndexes);
            }

            public static Vector128<byte> VectorTableLookupExtension(Vector128<byte> defaultValues, (Vector128<byte>, Vector128<byte>, Vector128<byte>, Vector128<byte>) table, Vector128<byte> byteIndexes)
            {
                return LookupExtension4(defaultValues, table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
            }

            public static Vector128<sbyte> VectorTableLookupExtension(Vector128<sbyte> defaultValues, (Vector128<sbyte>, Vector128<sbyte>) table, Vector128<sbyte> byteIndexes)
            {
                return LookupExtension2(defaultValues, table.Item1, table.Item2, byteIndexes);
            }

            public static Vector128<sbyte> VectorTableLookupExtension(Vector128<sbyte> defaultValues, (Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector128<sbyte> byteIndexes)
            {
                return LookupExtension3(defaultValues, table.Item1, table.Item2, table.Item3, byteIndexes);
            }

            public static Vector128<sbyte> VectorTableLookupExtension(Vector128<sbyte> defaultValues, (Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>) table, Vector128<sbyte> byteIndexes)
            {
                return LookupExtension4(defaultValues, table.Item1, table.Item2, table.Item3, table.Item4, byteIndexes);
            }
        }
    }
}

// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The arithmetic of half precision numbers (FEAT_FP16). A half precision number is its 16 bits in a ushort. IsSupported is true in a build with "--simd-extension fp16" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-fp16")]
    public abstract class Fp16 : ArmBase
    {
        internal Fp16() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Fp16_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Fp16_Add_v128u16_v128u16")]
        public static extern Vector128<ushort> Add(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Subtract_v128u16_v128u16")]
        public static extern Vector128<ushort> Subtract(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Multiply_v128u16_v128u16")]
        public static extern Vector128<ushort> Multiply(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Divide_v128u16_v128u16")]
        public static extern Vector128<ushort> Divide(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Max_v128u16_v128u16")]
        public static extern Vector128<ushort> Max(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Min_v128u16_v128u16")]
        public static extern Vector128<ushort> Min(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MaxNumber_v128u16_v128u16")]
        public static extern Vector128<ushort> MaxNumber(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MinNumber_v128u16_v128u16")]
        public static extern Vector128<ushort> MinNumber(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteDifference_v128u16_v128u16")]
        public static extern Vector128<ushort> AbsoluteDifference(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MultiplyExtended_v128u16_v128u16")]
        public static extern Vector128<ushort> MultiplyExtended(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AddPairwise_v128u16_v128u16")]
        public static extern Vector128<ushort> AddPairwise(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MaxPairwise_v128u16_v128u16")]
        public static extern Vector128<ushort> MaxPairwise(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MinPairwise_v128u16_v128u16")]
        public static extern Vector128<ushort> MinPairwise(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MaxNumberPairwise_v128u16_v128u16")]
        public static extern Vector128<ushort> MaxNumberPairwise(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MinNumberPairwise_v128u16_v128u16")]
        public static extern Vector128<ushort> MinNumberPairwise(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Abs_v128u16")]
        public static extern Vector128<ushort> Abs(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_Negate_v128u16")]
        public static extern Vector128<ushort> Negate(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_Sqrt_v128u16")]
        public static extern Vector128<ushort> Sqrt(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToNearest_v128u16")]
        public static extern Vector128<ushort> RoundToNearest(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundAwayFromZero_v128u16")]
        public static extern Vector128<ushort> RoundAwayFromZero(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToNegativeInfinity_v128u16")]
        public static extern Vector128<ushort> RoundToNegativeInfinity(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToPositiveInfinity_v128u16")]
        public static extern Vector128<ushort> RoundToPositiveInfinity(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToZero_v128u16")]
        public static extern Vector128<ushort> RoundToZero(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_FusedMultiplyAdd_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> FusedMultiplyAdd(Vector128<ushort> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_FusedMultiplySubtract_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> FusedMultiplySubtract(Vector128<ushort> minuend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareGreaterThan_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareGreaterThan(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareGreaterThanOrEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareGreaterThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareLessThan_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareLessThan(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareLessThanOrEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> CompareLessThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareGreaterThan_v128u16_v128u16")]
        public static extern Vector128<ushort> AbsoluteCompareGreaterThan(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareGreaterThanOrEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> AbsoluteCompareGreaterThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareLessThan_v128u16_v128u16")]
        public static extern Vector128<ushort> AbsoluteCompareLessThan(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareLessThanOrEqual_v128u16_v128u16")]
        public static extern Vector128<ushort> AbsoluteCompareLessThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToZero_v128u16")]
        public static extern Vector128<short> ConvertToInt16RoundToZero(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToZero_v128u16")]
        public static extern Vector128<ushort> ConvertToUInt16RoundToZero(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToEven_v128u16")]
        public static extern Vector128<short> ConvertToInt16RoundToEven(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToEven_v128u16")]
        public static extern Vector128<ushort> ConvertToUInt16RoundToEven(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundAwayFromZero_v128u16")]
        public static extern Vector128<short> ConvertToInt16RoundAwayFromZero(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundAwayFromZero_v128u16")]
        public static extern Vector128<ushort> ConvertToUInt16RoundAwayFromZero(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToNegativeInfinity_v128u16")]
        public static extern Vector128<short> ConvertToInt16RoundToNegativeInfinity(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToNegativeInfinity_v128u16")]
        public static extern Vector128<ushort> ConvertToUInt16RoundToNegativeInfinity(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToPositiveInfinity_v128u16")]
        public static extern Vector128<short> ConvertToInt16RoundToPositiveInfinity(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToPositiveInfinity_v128u16")]
        public static extern Vector128<ushort> ConvertToUInt16RoundToPositiveInfinity(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToHalf_v128i16")]
        public static extern Vector128<ushort> ConvertToHalf(Vector128<short> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToHalfUnsigned_v128u16")]
        public static extern Vector128<ushort> ConvertToHalfUnsigned(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_Add_v64u16_v64u16")]
        public static extern Vector64<ushort> Add(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Subtract_v64u16_v64u16")]
        public static extern Vector64<ushort> Subtract(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Multiply_v64u16_v64u16")]
        public static extern Vector64<ushort> Multiply(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Divide_v64u16_v64u16")]
        public static extern Vector64<ushort> Divide(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Max_v64u16_v64u16")]
        public static extern Vector64<ushort> Max(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Min_v64u16_v64u16")]
        public static extern Vector64<ushort> Min(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MaxNumber_v64u16_v64u16")]
        public static extern Vector64<ushort> MaxNumber(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MinNumber_v64u16_v64u16")]
        public static extern Vector64<ushort> MinNumber(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteDifference_v64u16_v64u16")]
        public static extern Vector64<ushort> AbsoluteDifference(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MultiplyExtended_v64u16_v64u16")]
        public static extern Vector64<ushort> MultiplyExtended(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AddPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> AddPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MaxPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> MaxPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MinPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> MinPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MaxNumberPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> MaxNumberPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_MinNumberPairwise_v64u16_v64u16")]
        public static extern Vector64<ushort> MinNumberPairwise(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_Abs_v64u16")]
        public static extern Vector64<ushort> Abs(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_Negate_v64u16")]
        public static extern Vector64<ushort> Negate(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_Sqrt_v64u16")]
        public static extern Vector64<ushort> Sqrt(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToNearest_v64u16")]
        public static extern Vector64<ushort> RoundToNearest(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundAwayFromZero_v64u16")]
        public static extern Vector64<ushort> RoundAwayFromZero(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToNegativeInfinity_v64u16")]
        public static extern Vector64<ushort> RoundToNegativeInfinity(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToPositiveInfinity_v64u16")]
        public static extern Vector64<ushort> RoundToPositiveInfinity(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_RoundToZero_v64u16")]
        public static extern Vector64<ushort> RoundToZero(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_FusedMultiplyAdd_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> FusedMultiplyAdd(Vector64<ushort> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_FusedMultiplySubtract_v64u16_v64u16_v64u16")]
        public static extern Vector64<ushort> FusedMultiplySubtract(Vector64<ushort> minuend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareGreaterThan_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareGreaterThan(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareGreaterThanOrEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareGreaterThanOrEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareLessThan_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareLessThan(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_CompareLessThanOrEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> CompareLessThanOrEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareGreaterThan_v64u16_v64u16")]
        public static extern Vector64<ushort> AbsoluteCompareGreaterThan(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareGreaterThanOrEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> AbsoluteCompareGreaterThanOrEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareLessThan_v64u16_v64u16")]
        public static extern Vector64<ushort> AbsoluteCompareLessThan(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_AbsoluteCompareLessThanOrEqual_v64u16_v64u16")]
        public static extern Vector64<ushort> AbsoluteCompareLessThanOrEqual(Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToZero_v64u16")]
        public static extern Vector64<short> ConvertToInt16RoundToZero(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToZero_v64u16")]
        public static extern Vector64<ushort> ConvertToUInt16RoundToZero(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToEven_v64u16")]
        public static extern Vector64<short> ConvertToInt16RoundToEven(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToEven_v64u16")]
        public static extern Vector64<ushort> ConvertToUInt16RoundToEven(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundAwayFromZero_v64u16")]
        public static extern Vector64<short> ConvertToInt16RoundAwayFromZero(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundAwayFromZero_v64u16")]
        public static extern Vector64<ushort> ConvertToUInt16RoundAwayFromZero(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToNegativeInfinity_v64u16")]
        public static extern Vector64<short> ConvertToInt16RoundToNegativeInfinity(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToNegativeInfinity_v64u16")]
        public static extern Vector64<ushort> ConvertToUInt16RoundToNegativeInfinity(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToInt16RoundToPositiveInfinity_v64u16")]
        public static extern Vector64<short> ConvertToInt16RoundToPositiveInfinity(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToUInt16RoundToPositiveInfinity_v64u16")]
        public static extern Vector64<ushort> ConvertToUInt16RoundToPositiveInfinity(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToHalf_v64i16")]
        public static extern Vector64<ushort> ConvertToHalf(Vector64<short> value);

        [CS2X.Native("cs2x_arm_Fp16_ConvertToHalfUnsigned_v64u16")]
        public static extern Vector64<ushort> ConvertToHalfUnsigned(Vector64<ushort> value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension fp16" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-fp16")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Fp16_Arm64_IsSupported")] get; }
        }
    }
}

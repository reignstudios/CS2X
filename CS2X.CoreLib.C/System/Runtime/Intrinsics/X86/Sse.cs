// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>SSE. IsSupported is true in a build with "--simd-level x86-64-v1" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-sse")]
    public abstract class Sse : X86Base
    {
        internal Sse() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sse_Add_v128f32_v128f32")]
        public static extern Vector128<float> Add(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Subtract_v128f32_v128f32")]
        public static extern Vector128<float> Subtract(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Multiply_v128f32_v128f32")]
        public static extern Vector128<float> Multiply(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Divide_v128f32_v128f32")]
        public static extern Vector128<float> Divide(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_And_v128f32_v128f32")]
        public static extern Vector128<float> And(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Or_v128f32_v128f32")]
        public static extern Vector128<float> Or(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Xor_v128f32_v128f32")]
        public static extern Vector128<float> Xor(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_AndNot_v128f32_v128f32")]
        public static extern Vector128<float> AndNot(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Min_v128f32_v128f32")]
        public static extern Vector128<float> Min(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Max_v128f32_v128f32")]
        public static extern Vector128<float> Max(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_AddScalar_v128f32_v128f32")]
        public static extern Vector128<float> AddScalar(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_SubtractScalar_v128f32_v128f32")]
        public static extern Vector128<float> SubtractScalar(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_MultiplyScalar_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyScalar(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_DivideScalar_v128f32_v128f32")]
        public static extern Vector128<float> DivideScalar(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_MinScalar_v128f32_v128f32")]
        public static extern Vector128<float> MinScalar(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_MaxScalar_v128f32_v128f32")]
        public static extern Vector128<float> MaxScalar(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_Sqrt_v128f32")]
        public static extern Vector128<float> Sqrt(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_SqrtScalar_v128f32")]
        public static extern Vector128<float> SqrtScalar(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_Reciprocal_v128f32")]
        public static extern Vector128<float> Reciprocal(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_ReciprocalScalar_v128f32")]
        public static extern Vector128<float> ReciprocalScalar(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_ReciprocalSqrt_v128f32")]
        public static extern Vector128<float> ReciprocalSqrt(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_ReciprocalSqrtScalar_v128f32")]
        public static extern Vector128<float> ReciprocalSqrtScalar(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_CompareEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareNotEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareNotEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareLessThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareLessThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareGreaterThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareGreaterThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareNotLessThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareNotLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareNotLessThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareNotLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareNotGreaterThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareNotGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareNotGreaterThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareNotGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareOrdered_v128f32_v128f32")]
        public static extern Vector128<float> CompareOrdered(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareUnordered_v128f32_v128f32")]
        public static extern Vector128<float> CompareUnordered(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarNotEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarNotEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarLessThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarLessThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarGreaterThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarGreaterThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarNotLessThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarNotLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarNotLessThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarNotLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarNotGreaterThan_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarNotGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarNotGreaterThanOrEqual_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarNotGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarOrdered_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarOrdered(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarUnordered_v128f32_v128f32")]
        public static extern Vector128<float> CompareScalarUnordered(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarOrderedEqual_v128f32_v128f32")]
        public static extern bool CompareScalarOrderedEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarOrderedNotEqual_v128f32_v128f32")]
        public static extern bool CompareScalarOrderedNotEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarOrderedLessThan_v128f32_v128f32")]
        public static extern bool CompareScalarOrderedLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarOrderedLessThanOrEqual_v128f32_v128f32")]
        public static extern bool CompareScalarOrderedLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarOrderedGreaterThan_v128f32_v128f32")]
        public static extern bool CompareScalarOrderedGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarOrderedGreaterThanOrEqual_v128f32_v128f32")]
        public static extern bool CompareScalarOrderedGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarUnorderedEqual_v128f32_v128f32")]
        public static extern bool CompareScalarUnorderedEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarUnorderedNotEqual_v128f32_v128f32")]
        public static extern bool CompareScalarUnorderedNotEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarUnorderedLessThan_v128f32_v128f32")]
        public static extern bool CompareScalarUnorderedLessThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarUnorderedLessThanOrEqual_v128f32_v128f32")]
        public static extern bool CompareScalarUnorderedLessThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarUnorderedGreaterThan_v128f32_v128f32")]
        public static extern bool CompareScalarUnorderedGreaterThan(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_CompareScalarUnorderedGreaterThanOrEqual_v128f32_v128f32")]
        public static extern bool CompareScalarUnorderedGreaterThanOrEqual(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_ConvertToInt32_v128f32")]
        public static extern int ConvertToInt32(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_ConvertToInt32WithTruncation_v128f32")]
        public static extern int ConvertToInt32WithTruncation(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_ConvertScalarToVector128Single_v128f32_i32")]
        public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, int value);

        [CS2X.Native("cs2x_x86_Sse_StoreFence")]
        public static extern void StoreFence();

        [CS2X.Native("cs2x_x86_Sse_MoveHighToLow_v128f32_v128f32")]
        public static extern Vector128<float> MoveHighToLow(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_MoveLowToHigh_v128f32_v128f32")]
        public static extern Vector128<float> MoveLowToHigh(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_MoveScalar_v128f32_v128f32")]
        public static extern Vector128<float> MoveScalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_MoveMask_v128f32")]
        public static extern int MoveMask(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_Shuffle_v128f32_v128f32_u8")]
        public static extern Vector128<float> Shuffle(Vector128<float> left, Vector128<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Sse_UnpackHigh_v128f32_v128f32")]
        public static extern Vector128<float> UnpackHigh(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_UnpackLow_v128f32_v128f32")]
        public static extern Vector128<float> UnpackLow(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse_ReciprocalScalar_v128f32_v128f32")]
        public static extern Vector128<float> ReciprocalScalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_ReciprocalSqrtScalar_v128f32_v128f32")]
        public static extern Vector128<float> ReciprocalSqrtScalar(Vector128<float> upper, Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse_SqrtScalar_v128f32_v128f32")]
        public static extern Vector128<float> SqrtScalar(Vector128<float> upper, Vector128<float> value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v1" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-sse")]
        public new abstract class X64 : X86Base.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Sse_X64_ConvertToInt64_v128f32")]
            public static extern long ConvertToInt64(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Sse_X64_ConvertToInt64WithTruncation_v128f32")]
            public static extern long ConvertToInt64WithTruncation(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Sse_X64_ConvertScalarToVector128Single_v128f32_i64")]
            public static extern Vector128<float> ConvertScalarToVector128Single(Vector128<float> upper, long value);
        }
    }
}

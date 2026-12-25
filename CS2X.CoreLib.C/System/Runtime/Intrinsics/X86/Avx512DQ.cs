// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-512 DQ. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512dq")]
    public abstract class Avx512DQ : Avx512F
    {
        internal Avx512DQ() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512DQ_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512DQ_And_v512f32_v512f32")]
        public static extern Vector512<float> And(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_Or_v512f32_v512f32")]
        public static extern Vector512<float> Or(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_Xor_v512f32_v512f32")]
        public static extern Vector512<float> Xor(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_AndNot_v512f32_v512f32")]
        public static extern Vector512<float> AndNot(Vector512<float> left, Vector512<float> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_Range_v512f32_v512f32_u8")]
        public static extern Vector512<float> Range(Vector512<float> left, Vector512<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_Reduce_v512f32_u8")]
        public static extern Vector512<float> Reduce(Vector512<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_And_v512f64_v512f64")]
        public static extern Vector512<double> And(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_Or_v512f64_v512f64")]
        public static extern Vector512<double> Or(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_Xor_v512f64_v512f64")]
        public static extern Vector512<double> Xor(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_AndNot_v512f64_v512f64")]
        public static extern Vector512<double> AndNot(Vector512<double> left, Vector512<double> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_Range_v512f64_v512f64_u8")]
        public static extern Vector512<double> Range(Vector512<double> left, Vector512<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_Reduce_v512f64_u8")]
        public static extern Vector512<double> Reduce(Vector512<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_MultiplyLow_v512i64_v512i64")]
        public static extern Vector512<long> MultiplyLow(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_MultiplyLow_v512u64_v512u64")]
        public static extern Vector512<ulong> MultiplyLow(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Int64_v512f64")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Int64_v256f32")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Int64WithTruncation_v512f64")]
        public static extern Vector512<long> ConvertToVector512Int64WithTruncation(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Int64WithTruncation_v256f32")]
        public static extern Vector512<long> ConvertToVector512Int64WithTruncation(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512UInt64_v512f64")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512UInt64_v256f32")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512UInt64WithTruncation_v512f64")]
        public static extern Vector512<ulong> ConvertToVector512UInt64WithTruncation(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512UInt64WithTruncation_v256f32")]
        public static extern Vector512<ulong> ConvertToVector512UInt64WithTruncation(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Double_v512i64")]
        public static extern Vector512<double> ConvertToVector512Double(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Double_v512u64")]
        public static extern Vector512<double> ConvertToVector512Double(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector256Single_v512i64")]
        public static extern Vector256<float> ConvertToVector256Single(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector256Single_v512u64")]
        public static extern Vector256<float> ConvertToVector256Single(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_ExtractVector128_v512f64_u8")]
        public static new extern Vector128<double> ExtractVector128(Vector512<double> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_ExtractVector128_v512i64_u8")]
        public static new extern Vector128<long> ExtractVector128(Vector512<long> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_ExtractVector128_v512u64_u8")]
        public static new extern Vector128<ulong> ExtractVector128(Vector512<ulong> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_ExtractVector256_v512f32_u8")]
        public static new extern Vector256<float> ExtractVector256(Vector512<float> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_ExtractVector256_v512i32_u8")]
        public static new extern Vector256<int> ExtractVector256(Vector512<int> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_ExtractVector256_v512u32_u8")]
        public static new extern Vector256<uint> ExtractVector256(Vector512<uint> value, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_InsertVector128_v512f64_v128f64_u8")]
        public static new extern Vector512<double> InsertVector128(Vector512<double> value, Vector128<double> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_InsertVector128_v512i64_v128i64_u8")]
        public static new extern Vector512<long> InsertVector128(Vector512<long> value, Vector128<long> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_InsertVector128_v512u64_v128u64_u8")]
        public static new extern Vector512<ulong> InsertVector128(Vector512<ulong> value, Vector128<ulong> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_InsertVector256_v512f32_v256f32_u8")]
        public static new extern Vector512<float> InsertVector256(Vector512<float> value, Vector256<float> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_InsertVector256_v512i32_v256i32_u8")]
        public static new extern Vector512<int> InsertVector256(Vector512<int> value, Vector256<int> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_InsertVector256_v512u32_v256u32_u8")]
        public static new extern Vector512<uint> InsertVector256(Vector512<uint> value, Vector256<uint> data, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_x86_Avx512DQ_BroadcastPairScalarToVector512_v128i32")]
        public static extern Vector512<int> BroadcastPairScalarToVector512(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_BroadcastPairScalarToVector512_v128u32")]
        public static extern Vector512<uint> BroadcastPairScalarToVector512(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_BroadcastPairScalarToVector512_v128f32")]
        public static extern Vector512<float> BroadcastPairScalarToVector512(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128f64")]
        public static new extern int MoveMask(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128i16")]
        public static extern int MoveMask(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128i32")]
        public static extern int MoveMask(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128i64")]
        public static extern int MoveMask(Vector128<long> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128f32")]
        public static new extern int MoveMask(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128u16")]
        public static extern int MoveMask(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128u32")]
        public static extern int MoveMask(Vector128<uint> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v128u64")]
        public static extern int MoveMask(Vector128<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v256f64")]
        public static new extern int MoveMask(Vector256<double> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v256i32")]
        public static extern int MoveMask(Vector256<int> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v256i64")]
        public static extern int MoveMask(Vector256<long> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v256f32")]
        public static new extern int MoveMask(Vector256<float> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v256u32")]
        public static extern int MoveMask(Vector256<uint> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v256u64")]
        public static extern int MoveMask(Vector256<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v512f64")]
        public static extern int MoveMask(Vector512<double> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v512i64")]
        public static extern int MoveMask(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_MoveMask_v512u64")]
        public static extern int MoveMask(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512DQ_Classify_v512f64_u8")]
        public static extern Vector512<double> Classify(Vector512<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_Classify_v512f32_u8")]
        public static extern Vector512<float> Classify(Vector512<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_ClassifyScalar_v128f64_u8")]
        public static extern Vector128<double> ClassifyScalar(Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_ClassifyScalar_v128f32_u8")]
        public static extern Vector128<float> ClassifyScalar(Vector128<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector256Single_v512i64_rm")]
        public static extern Vector256<float> ConvertToVector256Single(Vector512<long> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector256Single_v512u64_rm")]
        public static extern Vector256<float> ConvertToVector256Single(Vector512<ulong> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Double_v512i64_rm")]
        public static extern Vector512<double> ConvertToVector512Double(Vector512<long> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Double_v512u64_rm")]
        public static extern Vector512<double> ConvertToVector512Double(Vector512<ulong> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Int64_v256f32_rm")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector256<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512Int64_v512f64_rm")]
        public static extern Vector512<long> ConvertToVector512Int64(Vector512<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512UInt64_v256f32_rm")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector256<float> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_ConvertToVector512UInt64_v512f64_rm")]
        public static extern Vector512<ulong> ConvertToVector512UInt64(Vector512<double> value, [ConstantExpected] FloatRoundingMode mode);

        [CS2X.Native("cs2x_x86_Avx512DQ_RangeScalar_v128f64_v128f64_u8")]
        public static extern Vector128<double> RangeScalar(Vector128<double> left, Vector128<double> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_RangeScalar_v128f32_v128f32_u8")]
        public static extern Vector128<float> RangeScalar(Vector128<float> left, Vector128<float> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_ReduceScalar_v128f64_u8")]
        public static extern Vector128<double> ReduceScalar(Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_ReduceScalar_v128f64_v128f64_u8")]
        public static extern Vector128<double> ReduceScalar(Vector128<double> upper, Vector128<double> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_ReduceScalar_v128f32_u8")]
        public static extern Vector128<float> ReduceScalar(Vector128<float> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512DQ_ReduceScalar_v128f32_v128f32_u8")]
        public static extern Vector128<float> ReduceScalar(Vector128<float> upper, Vector128<float> value, [ConstantExpected] byte control);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512dq")]
        public new abstract class VL : Avx512F.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512DQ_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_MultiplyLow_v256i64_v256i64")]
            public static extern Vector256<long> MultiplyLow(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_MultiplyLow_v256u64_v256u64")]
            public static extern Vector256<ulong> MultiplyLow(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256Double_v256i64")]
            public static extern Vector256<double> ConvertToVector256Double(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256Double_v256u64")]
            public static extern Vector256<double> ConvertToVector256Double(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256Int64_v256f64")]
            public static extern Vector256<long> ConvertToVector256Int64(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256Int64WithTruncation_v256f64")]
            public static extern Vector256<long> ConvertToVector256Int64WithTruncation(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256UInt64_v256f64")]
            public static extern Vector256<ulong> ConvertToVector256UInt64(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256UInt64WithTruncation_v256f64")]
            public static extern Vector256<ulong> ConvertToVector256UInt64WithTruncation(Vector256<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256Int64_v128f32")]
            public static extern Vector256<long> ConvertToVector256Int64(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256Int64WithTruncation_v128f32")]
            public static extern Vector256<long> ConvertToVector256Int64WithTruncation(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256UInt64_v128f32")]
            public static extern Vector256<ulong> ConvertToVector256UInt64(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector256UInt64WithTruncation_v128f32")]
            public static extern Vector256<ulong> ConvertToVector256UInt64WithTruncation(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Single_v256i64")]
            public static extern Vector128<float> ConvertToVector128Single(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Single_v256u64")]
            public static extern Vector128<float> ConvertToVector128Single(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Range_v256f32_v256f32_u8")]
            public static extern Vector256<float> Range(Vector256<float> left, Vector256<float> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Reduce_v256f32_u8")]
            public static extern Vector256<float> Reduce(Vector256<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Range_v256f64_v256f64_u8")]
            public static extern Vector256<double> Range(Vector256<double> left, Vector256<double> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Reduce_v256f64_u8")]
            public static extern Vector256<double> Reduce(Vector256<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_MultiplyLow_v128i64_v128i64")]
            public static extern Vector128<long> MultiplyLow(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_MultiplyLow_v128u64_v128u64")]
            public static extern Vector128<ulong> MultiplyLow(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Double_v128i64")]
            public static extern Vector128<double> ConvertToVector128Double(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Double_v128u64")]
            public static extern Vector128<double> ConvertToVector128Double(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Int64_v128f64")]
            public static extern Vector128<long> ConvertToVector128Int64(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Int64WithTruncation_v128f64")]
            public static extern Vector128<long> ConvertToVector128Int64WithTruncation(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128UInt64_v128f64")]
            public static extern Vector128<ulong> ConvertToVector128UInt64(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128UInt64WithTruncation_v128f64")]
            public static extern Vector128<ulong> ConvertToVector128UInt64WithTruncation(Vector128<double> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Int64_v128f32")]
            public static extern Vector128<long> ConvertToVector128Int64(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Int64WithTruncation_v128f32")]
            public static extern Vector128<long> ConvertToVector128Int64WithTruncation(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128UInt64_v128f32")]
            public static extern Vector128<ulong> ConvertToVector128UInt64(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128UInt64WithTruncation_v128f32")]
            public static extern Vector128<ulong> ConvertToVector128UInt64WithTruncation(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Single_v128i64")]
            public static extern Vector128<float> ConvertToVector128Single(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_ConvertToVector128Single_v128u64")]
            public static extern Vector128<float> ConvertToVector128Single(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Range_v128f32_v128f32_u8")]
            public static extern Vector128<float> Range(Vector128<float> left, Vector128<float> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Reduce_v128f32_u8")]
            public static extern Vector128<float> Reduce(Vector128<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Range_v128f64_v128f64_u8")]
            public static extern Vector128<double> Range(Vector128<double> left, Vector128<double> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Reduce_v128f64_u8")]
            public static extern Vector128<double> Reduce(Vector128<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Classify_v128f64_u8")]
            public static extern Vector128<double> Classify(Vector128<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Classify_v128f32_u8")]
            public static extern Vector128<float> Classify(Vector128<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Classify_v256f64_u8")]
            public static extern Vector256<double> Classify(Vector256<double> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_Classify_v256f32_u8")]
            public static extern Vector256<float> Classify(Vector256<float> value, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_BroadcastPairScalarToVector128_v128i32")]
            public static extern Vector128<int> BroadcastPairScalarToVector128(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_BroadcastPairScalarToVector128_v128u32")]
            public static extern Vector128<uint> BroadcastPairScalarToVector128(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_BroadcastPairScalarToVector256_v128i32")]
            public static extern Vector256<int> BroadcastPairScalarToVector256(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_BroadcastPairScalarToVector256_v128f32")]
            public static extern Vector256<float> BroadcastPairScalarToVector256(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512DQ_VL_BroadcastPairScalarToVector256_v128u32")]
            public static extern Vector256<uint> BroadcastPairScalarToVector256(Vector128<uint> value);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512dq")]
        public new abstract class X64 : Avx512F.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512DQ_X64_IsSupported")] get; }
        }
    }
}

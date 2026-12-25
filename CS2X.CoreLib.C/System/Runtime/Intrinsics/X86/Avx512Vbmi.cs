// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-512 VBMI. IsSupported is true in a build with "--simd-extension avx512vbmi" (which needs "--simd-level x86-64-v4").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512vbmi")]
    public abstract class Avx512Vbmi : Avx512BW
    {
        internal Avx512Vbmi() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vbmi_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512Vbmi_PermuteVar64x8_v512i8_v512i8")]
        public static extern Vector512<sbyte> PermuteVar64x8(Vector512<sbyte> left, Vector512<sbyte> control);

        [CS2X.Native("cs2x_x86_Avx512Vbmi_PermuteVar64x8_v512u8_v512u8")]
        public static extern Vector512<byte> PermuteVar64x8(Vector512<byte> left, Vector512<byte> control);

        [CS2X.Native("cs2x_x86_Avx512Vbmi_PermuteVar64x8x2_v512i8_v512i8_v512i8")]
        public static extern Vector512<sbyte> PermuteVar64x8x2(Vector512<sbyte> lower, Vector512<sbyte> indices, Vector512<sbyte> upper);

        [CS2X.Native("cs2x_x86_Avx512Vbmi_PermuteVar64x8x2_v512u8_v512u8_v512u8")]
        public static extern Vector512<byte> PermuteVar64x8x2(Vector512<byte> lower, Vector512<byte> indices, Vector512<byte> upper);

        [CS2X.Native("cs2x_x86_Avx512Vbmi_MultiShift_v512u8_v512u64")]
        public static extern Vector512<byte> MultiShift(Vector512<byte> control, Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi_MultiShift_v512i8_v512i64")]
        public static extern Vector512<sbyte> MultiShift(Vector512<sbyte> control, Vector512<long> value);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512vbmi" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vbmi")]
        public new abstract class VL : Avx512BW.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar32x8_v256i8_v256i8")]
            public static extern Vector256<sbyte> PermuteVar32x8(Vector256<sbyte> left, Vector256<sbyte> control);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar32x8_v256u8_v256u8")]
            public static extern Vector256<byte> PermuteVar32x8(Vector256<byte> left, Vector256<byte> control);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar32x8x2_v256i8_v256i8_v256i8")]
            public static extern Vector256<sbyte> PermuteVar32x8x2(Vector256<sbyte> lower, Vector256<sbyte> indices, Vector256<sbyte> upper);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar32x8x2_v256u8_v256u8_v256u8")]
            public static extern Vector256<byte> PermuteVar32x8x2(Vector256<byte> lower, Vector256<byte> indices, Vector256<byte> upper);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar16x8_v128i8_v128i8")]
            public static extern Vector128<sbyte> PermuteVar16x8(Vector128<sbyte> left, Vector128<sbyte> control);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar16x8_v128u8_v128u8")]
            public static extern Vector128<byte> PermuteVar16x8(Vector128<byte> left, Vector128<byte> control);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar16x8x2_v128i8_v128i8_v128i8")]
            public static extern Vector128<sbyte> PermuteVar16x8x2(Vector128<sbyte> lower, Vector128<sbyte> indices, Vector128<sbyte> upper);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_PermuteVar16x8x2_v128u8_v128u8_v128u8")]
            public static extern Vector128<byte> PermuteVar16x8x2(Vector128<byte> lower, Vector128<byte> indices, Vector128<byte> upper);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_MultiShift_v128u8_v128u64")]
            public static extern Vector128<byte> MultiShift(Vector128<byte> control, Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_MultiShift_v128i8_v128i64")]
            public static extern Vector128<sbyte> MultiShift(Vector128<sbyte> control, Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_MultiShift_v256u8_v256u64")]
            public static extern Vector256<byte> MultiShift(Vector256<byte> control, Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi_VL_MultiShift_v256i8_v256i64")]
            public static extern Vector256<sbyte> MultiShift(Vector256<sbyte> control, Vector256<long> value);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512vbmi" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vbmi")]
        public new abstract class X64 : Avx512BW.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vbmi_X64_IsSupported")] get; }
        }
    }
}

// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-512 VBMI2. IsSupported is true in a build with "--simd-extension avx512vbmi2" (which needs "--simd-level x86-64-v4").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512vbmi2")]
    public abstract class Avx512Vbmi2 : Avx512Vbmi
    {
        internal Avx512Vbmi2() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vbmi2_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Compress_v512u8_v512u8_v512u8")]
        public static extern Vector512<byte> Compress(Vector512<byte> merge, Vector512<byte> mask, Vector512<byte> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Compress_v512i16_v512i16_v512i16")]
        public static extern Vector512<short> Compress(Vector512<short> merge, Vector512<short> mask, Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Compress_v512i8_v512i8_v512i8")]
        public static extern Vector512<sbyte> Compress(Vector512<sbyte> merge, Vector512<sbyte> mask, Vector512<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Compress_v512u16_v512u16_v512u16")]
        public static extern Vector512<ushort> Compress(Vector512<ushort> merge, Vector512<ushort> mask, Vector512<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Expand_v512u8_v512u8_v512u8")]
        public static extern Vector512<byte> Expand(Vector512<byte> merge, Vector512<byte> mask, Vector512<byte> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Expand_v512i16_v512i16_v512i16")]
        public static extern Vector512<short> Expand(Vector512<short> merge, Vector512<short> mask, Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Expand_v512i8_v512i8_v512i8")]
        public static extern Vector512<sbyte> Expand(Vector512<sbyte> merge, Vector512<sbyte> mask, Vector512<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512Vbmi2_Expand_v512u16_v512u16_v512u16")]
        public static extern Vector512<ushort> Expand(Vector512<ushort> merge, Vector512<ushort> mask, Vector512<ushort> value);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512vbmi2" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vbmi2")]
        public new abstract class VL : Avx512Vbmi.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v128u8_v128u8_v128u8")]
            public static extern Vector128<byte> Compress(Vector128<byte> merge, Vector128<byte> mask, Vector128<byte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v128i16_v128i16_v128i16")]
            public static extern Vector128<short> Compress(Vector128<short> merge, Vector128<short> mask, Vector128<short> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v128i8_v128i8_v128i8")]
            public static extern Vector128<sbyte> Compress(Vector128<sbyte> merge, Vector128<sbyte> mask, Vector128<sbyte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v128u16_v128u16_v128u16")]
            public static extern Vector128<ushort> Compress(Vector128<ushort> merge, Vector128<ushort> mask, Vector128<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v128u8_v128u8_v128u8")]
            public static extern Vector128<byte> Expand(Vector128<byte> merge, Vector128<byte> mask, Vector128<byte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v128i16_v128i16_v128i16")]
            public static extern Vector128<short> Expand(Vector128<short> merge, Vector128<short> mask, Vector128<short> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v128i8_v128i8_v128i8")]
            public static extern Vector128<sbyte> Expand(Vector128<sbyte> merge, Vector128<sbyte> mask, Vector128<sbyte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v128u16_v128u16_v128u16")]
            public static extern Vector128<ushort> Expand(Vector128<ushort> merge, Vector128<ushort> mask, Vector128<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v256u8_v256u8_v256u8")]
            public static extern Vector256<byte> Compress(Vector256<byte> merge, Vector256<byte> mask, Vector256<byte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v256i16_v256i16_v256i16")]
            public static extern Vector256<short> Compress(Vector256<short> merge, Vector256<short> mask, Vector256<short> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v256i8_v256i8_v256i8")]
            public static extern Vector256<sbyte> Compress(Vector256<sbyte> merge, Vector256<sbyte> mask, Vector256<sbyte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Compress_v256u16_v256u16_v256u16")]
            public static extern Vector256<ushort> Compress(Vector256<ushort> merge, Vector256<ushort> mask, Vector256<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v256u8_v256u8_v256u8")]
            public static extern Vector256<byte> Expand(Vector256<byte> merge, Vector256<byte> mask, Vector256<byte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v256i16_v256i16_v256i16")]
            public static extern Vector256<short> Expand(Vector256<short> merge, Vector256<short> mask, Vector256<short> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v256i8_v256i8_v256i8")]
            public static extern Vector256<sbyte> Expand(Vector256<sbyte> merge, Vector256<sbyte> mask, Vector256<sbyte> value);

            [CS2X.Native("cs2x_x86_Avx512Vbmi2_VL_Expand_v256u16_v256u16_v256u16")]
            public static extern Vector256<ushort> Expand(Vector256<ushort> merge, Vector256<ushort> mask, Vector256<ushort> value);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512vbmi2" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vbmi2")]
        public new abstract class X64 : Avx512Vbmi.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vbmi2_X64_IsSupported")] get; }
        }
    }
}

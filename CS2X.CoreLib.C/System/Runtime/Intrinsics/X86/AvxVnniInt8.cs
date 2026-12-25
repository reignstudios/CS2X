// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-VNNI-INT8. IsSupported is true in a build with "--simd-extension avxvnniint8" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avxvnniint8")]
    public abstract class AvxVnniInt8 : Avx2
    {
        internal AvxVnniInt8() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxVnniInt8_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAdd_v128i32_v128i8_v128u8")]
        public static extern Vector128<int> MultiplyWideningAndAdd(Vector128<int> addend, Vector128<sbyte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAdd_v128i32_v128i8_v128i8")]
        public static extern Vector128<int> MultiplyWideningAndAdd(Vector128<int> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAdd_v128u32_v128u8_v128u8")]
        public static extern Vector128<uint> MultiplyWideningAndAdd(Vector128<uint> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAddSaturate_v128i32_v128i8_v128u8")]
        public static extern Vector128<int> MultiplyWideningAndAddSaturate(Vector128<int> addend, Vector128<sbyte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAddSaturate_v128i32_v128i8_v128i8")]
        public static extern Vector128<int> MultiplyWideningAndAddSaturate(Vector128<int> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAddSaturate_v128u32_v128u8_v128u8")]
        public static extern Vector128<uint> MultiplyWideningAndAddSaturate(Vector128<uint> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAdd_v256i32_v256i8_v256u8")]
        public static extern Vector256<int> MultiplyWideningAndAdd(Vector256<int> addend, Vector256<sbyte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAdd_v256i32_v256i8_v256i8")]
        public static extern Vector256<int> MultiplyWideningAndAdd(Vector256<int> addend, Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAdd_v256u32_v256u8_v256u8")]
        public static extern Vector256<uint> MultiplyWideningAndAdd(Vector256<uint> addend, Vector256<byte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAddSaturate_v256i32_v256i8_v256u8")]
        public static extern Vector256<int> MultiplyWideningAndAddSaturate(Vector256<int> addend, Vector256<sbyte> left, Vector256<byte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAddSaturate_v256i32_v256i8_v256i8")]
        public static extern Vector256<int> MultiplyWideningAndAddSaturate(Vector256<int> addend, Vector256<sbyte> left, Vector256<sbyte> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt8_MultiplyWideningAndAddSaturate_v256u32_v256u8_v256u8")]
        public static extern Vector256<uint> MultiplyWideningAndAddSaturate(Vector256<uint> addend, Vector256<byte> left, Vector256<byte> right);

        /// <summary>The same instructions on vectors of 512 bits. IsSupported is true in a build with no build.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avxvnniint8")]
        public abstract class V512
        {
            internal V512() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxVnniInt8_V512_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_AvxVnniInt8_V512_MultiplyWideningAndAdd_v512i32_v512i8_v512u8")]
            public static extern Vector512<int> MultiplyWideningAndAdd(Vector512<int> addend, Vector512<sbyte> left, Vector512<byte> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt8_V512_MultiplyWideningAndAdd_v512i32_v512i8_v512i8")]
            public static extern Vector512<int> MultiplyWideningAndAdd(Vector512<int> addend, Vector512<sbyte> left, Vector512<sbyte> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt8_V512_MultiplyWideningAndAdd_v512u32_v512u8_v512u8")]
            public static extern Vector512<uint> MultiplyWideningAndAdd(Vector512<uint> addend, Vector512<byte> left, Vector512<byte> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt8_V512_MultiplyWideningAndAddSaturate_v512i32_v512i8_v512u8")]
            public static extern Vector512<int> MultiplyWideningAndAddSaturate(Vector512<int> addend, Vector512<sbyte> left, Vector512<byte> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt8_V512_MultiplyWideningAndAddSaturate_v512i32_v512i8_v512i8")]
            public static extern Vector512<int> MultiplyWideningAndAddSaturate(Vector512<int> addend, Vector512<sbyte> left, Vector512<sbyte> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt8_V512_MultiplyWideningAndAddSaturate_v512u32_v512u8_v512u8")]
            public static extern Vector512<uint> MultiplyWideningAndAddSaturate(Vector512<uint> addend, Vector512<byte> left, Vector512<byte> right);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avxvnniint8" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avxvnniint8")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxVnniInt8_X64_IsSupported")] get; }
        }
    }
}

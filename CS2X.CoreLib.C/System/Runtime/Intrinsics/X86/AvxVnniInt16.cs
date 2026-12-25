// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-VNNI-INT16. IsSupported is true in a build with "--simd-extension avxvnniint16" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avxvnniint16")]
    public abstract class AvxVnniInt16 : Avx2
    {
        internal AvxVnniInt16() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxVnniInt16_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAdd_v128i32_v128i16_v128u16")]
        public static extern Vector128<int> MultiplyWideningAndAdd(Vector128<int> addend, Vector128<short> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAdd_v128i32_v128u16_v128i16")]
        public static extern Vector128<int> MultiplyWideningAndAdd(Vector128<int> addend, Vector128<ushort> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAdd_v128u32_v128u16_v128u16")]
        public static extern Vector128<uint> MultiplyWideningAndAdd(Vector128<uint> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAddSaturate_v128i32_v128i16_v128u16")]
        public static extern Vector128<int> MultiplyWideningAndAddSaturate(Vector128<int> addend, Vector128<short> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAddSaturate_v128i32_v128u16_v128i16")]
        public static extern Vector128<int> MultiplyWideningAndAddSaturate(Vector128<int> addend, Vector128<ushort> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAddSaturate_v128u32_v128u16_v128u16")]
        public static extern Vector128<uint> MultiplyWideningAndAddSaturate(Vector128<uint> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAdd_v256i32_v256i16_v256u16")]
        public static extern Vector256<int> MultiplyWideningAndAdd(Vector256<int> addend, Vector256<short> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAdd_v256i32_v256u16_v256i16")]
        public static extern Vector256<int> MultiplyWideningAndAdd(Vector256<int> addend, Vector256<ushort> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAdd_v256u32_v256u16_v256u16")]
        public static extern Vector256<uint> MultiplyWideningAndAdd(Vector256<uint> addend, Vector256<ushort> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAddSaturate_v256i32_v256i16_v256u16")]
        public static extern Vector256<int> MultiplyWideningAndAddSaturate(Vector256<int> addend, Vector256<short> left, Vector256<ushort> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAddSaturate_v256i32_v256u16_v256i16")]
        public static extern Vector256<int> MultiplyWideningAndAddSaturate(Vector256<int> addend, Vector256<ushort> left, Vector256<short> right);

        [CS2X.Native("cs2x_x86_AvxVnniInt16_MultiplyWideningAndAddSaturate_v256u32_v256u16_v256u16")]
        public static extern Vector256<uint> MultiplyWideningAndAddSaturate(Vector256<uint> addend, Vector256<ushort> left, Vector256<ushort> right);

        /// <summary>The same instructions on vectors of 512 bits. IsSupported is true in a build with no build.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avxvnniint16")]
        public abstract class V512
        {
            internal V512() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxVnniInt16_V512_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_AvxVnniInt16_V512_MultiplyWideningAndAdd_v512i32_v512i16_v512u16")]
            public static extern Vector512<int> MultiplyWideningAndAdd(Vector512<int> addend, Vector512<short> left, Vector512<ushort> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt16_V512_MultiplyWideningAndAdd_v512i32_v512u16_v512i16")]
            public static extern Vector512<int> MultiplyWideningAndAdd(Vector512<int> addend, Vector512<ushort> left, Vector512<short> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt16_V512_MultiplyWideningAndAdd_v512u32_v512u16_v512u16")]
            public static extern Vector512<uint> MultiplyWideningAndAdd(Vector512<uint> addend, Vector512<ushort> left, Vector512<ushort> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt16_V512_MultiplyWideningAndAddSaturate_v512i32_v512i16_v512u16")]
            public static extern Vector512<int> MultiplyWideningAndAddSaturate(Vector512<int> addend, Vector512<short> left, Vector512<ushort> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt16_V512_MultiplyWideningAndAddSaturate_v512i32_v512u16_v512i16")]
            public static extern Vector512<int> MultiplyWideningAndAddSaturate(Vector512<int> addend, Vector512<ushort> left, Vector512<short> right);

            [CS2X.Native("cs2x_x86_AvxVnniInt16_V512_MultiplyWideningAndAddSaturate_v512u32_v512u16_v512u16")]
            public static extern Vector512<uint> MultiplyWideningAndAddSaturate(Vector512<uint> addend, Vector512<ushort> left, Vector512<ushort> right);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avxvnniint16" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avxvnniint16")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxVnniInt16_X64_IsSupported")] get; }
        }
    }
}

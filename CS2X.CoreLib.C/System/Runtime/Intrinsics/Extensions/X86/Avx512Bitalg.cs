// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>AVX-512 BITALG. IsSupported is true in a build with "--simd-extension avx512bitalg" (which needs "--simd-level x86-64-v4").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512bitalg")]
    public abstract class Avx512Bitalg : Avx512BW
    {
        internal Avx512Bitalg() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Bitalg_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512Bitalg_PopCount_v512u8")]
        public static extern Vector512<byte> PopCount(Vector512<byte> value);

        [CS2X.Native("cs2x_x86_Avx512Bitalg_PopCount_v512i8")]
        public static extern Vector512<sbyte> PopCount(Vector512<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512Bitalg_PopCount_v512i16")]
        public static extern Vector512<short> PopCount(Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512Bitalg_PopCount_v512u16")]
        public static extern Vector512<ushort> PopCount(Vector512<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512Bitalg_ShuffleBits_v512u64_v512u8")]
        public static extern Vector512<byte> ShuffleBits(Vector512<ulong> value, Vector512<byte> indices);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512bitalg" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512bitalg")]
        public new abstract class VL : Avx512BW.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v128u8")]
            public static extern Vector128<byte> PopCount(Vector128<byte> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v128i8")]
            public static extern Vector128<sbyte> PopCount(Vector128<sbyte> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v128i16")]
            public static extern Vector128<short> PopCount(Vector128<short> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v128u16")]
            public static extern Vector128<ushort> PopCount(Vector128<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_ShuffleBits_v128u64_v128u8")]
            public static extern Vector128<byte> ShuffleBits(Vector128<ulong> value, Vector128<byte> indices);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v256u8")]
            public static extern Vector256<byte> PopCount(Vector256<byte> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v256i8")]
            public static extern Vector256<sbyte> PopCount(Vector256<sbyte> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v256i16")]
            public static extern Vector256<short> PopCount(Vector256<short> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_PopCount_v256u16")]
            public static extern Vector256<ushort> PopCount(Vector256<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512Bitalg_VL_ShuffleBits_v256u64_v256u8")]
            public static extern Vector256<byte> ShuffleBits(Vector256<ulong> value, Vector256<byte> indices);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512bitalg" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512bitalg")]
        public new abstract class X64 : Avx512BW.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Bitalg_X64_IsSupported")] get; }
        }
    }
}

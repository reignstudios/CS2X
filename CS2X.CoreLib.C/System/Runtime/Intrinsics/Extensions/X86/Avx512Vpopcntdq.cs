// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>AVX-512 VPOPCNTDQ. IsSupported is true in a build with "--simd-extension avx512vpopcntdq" (which needs "--simd-level x86-64-v4").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512vpopcntdq")]
    public abstract class Avx512Vpopcntdq : Avx512F
    {
        internal Avx512Vpopcntdq() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_PopCount_v512i32")]
        public static extern Vector512<int> PopCount(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_PopCount_v512u32")]
        public static extern Vector512<uint> PopCount(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_PopCount_v512i64")]
        public static extern Vector512<long> PopCount(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_PopCount_v512u64")]
        public static extern Vector512<ulong> PopCount(Vector512<ulong> value);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512vpopcntdq" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vpopcntdq")]
        public new abstract class VL : Avx512F.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128i32")]
            public static extern Vector128<int> PopCount(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128u32")]
            public static extern Vector128<uint> PopCount(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128i64")]
            public static extern Vector128<long> PopCount(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v128u64")]
            public static extern Vector128<ulong> PopCount(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256i32")]
            public static extern Vector256<int> PopCount(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256u32")]
            public static extern Vector256<uint> PopCount(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256i64")]
            public static extern Vector256<long> PopCount(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_VL_PopCount_v256u64")]
            public static extern Vector256<ulong> PopCount(Vector256<ulong> value);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512vpopcntdq" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vpopcntdq")]
        public new abstract class X64 : Avx512F.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vpopcntdq_X64_IsSupported")] get; }
        }
    }
}

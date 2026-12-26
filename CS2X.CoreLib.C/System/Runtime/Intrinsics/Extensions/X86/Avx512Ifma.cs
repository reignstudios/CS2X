// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>AVX-512 IFMA. IsSupported is true in a build with "--simd-extension avx512ifma" (which needs "--simd-level x86-64-v4").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512ifma")]
    public abstract class Avx512Ifma : Avx512F
    {
        internal Avx512Ifma() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Ifma_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512Ifma_MultiplyAdd52Low_v512u64_v512u64_v512u64")]
        public static extern Vector512<ulong> MultiplyAdd52Low(Vector512<ulong> addend, Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512Ifma_MultiplyAdd52High_v512u64_v512u64_v512u64")]
        public static extern Vector512<ulong> MultiplyAdd52High(Vector512<ulong> addend, Vector512<ulong> left, Vector512<ulong> right);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512ifma" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512ifma")]
        public new abstract class VL : Avx512F.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Ifma_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512Ifma_VL_MultiplyAdd52Low_v128u64_v128u64_v128u64")]
            public static extern Vector128<ulong> MultiplyAdd52Low(Vector128<ulong> addend, Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512Ifma_VL_MultiplyAdd52High_v128u64_v128u64_v128u64")]
            public static extern Vector128<ulong> MultiplyAdd52High(Vector128<ulong> addend, Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512Ifma_VL_MultiplyAdd52Low_v256u64_v256u64_v256u64")]
            public static extern Vector256<ulong> MultiplyAdd52Low(Vector256<ulong> addend, Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512Ifma_VL_MultiplyAdd52High_v256u64_v256u64_v256u64")]
            public static extern Vector256<ulong> MultiplyAdd52High(Vector256<ulong> addend, Vector256<ulong> left, Vector256<ulong> right);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512ifma" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512ifma")]
        public new abstract class X64 : Avx512F.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Ifma_X64_IsSupported")] get; }
        }
    }
}

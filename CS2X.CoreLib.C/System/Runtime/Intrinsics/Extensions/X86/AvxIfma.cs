// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>AVX-IFMA. IsSupported is true in a build with "--simd-extension avxifma" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avxifma")]
    public abstract class AvxIfma : Avx2
    {
        internal AvxIfma() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxIfma_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_AvxIfma_MultiplyAdd52Low_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> MultiplyAdd52Low(Vector128<ulong> addend, Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_AvxIfma_MultiplyAdd52High_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> MultiplyAdd52High(Vector128<ulong> addend, Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_AvxIfma_MultiplyAdd52Low_v256u64_v256u64_v256u64")]
        public static extern Vector256<ulong> MultiplyAdd52Low(Vector256<ulong> addend, Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_AvxIfma_MultiplyAdd52High_v256u64_v256u64_v256u64")]
        public static extern Vector256<ulong> MultiplyAdd52High(Vector256<ulong> addend, Vector256<ulong> left, Vector256<ulong> right);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avxifma" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avxifma")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxIfma_X64_IsSupported")] get; }
        }
    }
}

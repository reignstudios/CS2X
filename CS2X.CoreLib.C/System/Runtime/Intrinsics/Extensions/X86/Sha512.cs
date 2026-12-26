// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>The SHA-512 instructions. IsSupported is true in a build with "--simd-extension sha512" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-sha512")]
    public abstract class Sha512 : Avx2
    {
        internal Sha512() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sha512_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sha512_MessageSchedule1_v256u64_v128u64")]
        public static extern Vector256<ulong> MessageSchedule1(Vector256<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_x86_Sha512_MessageSchedule2_v256u64_v256u64")]
        public static extern Vector256<ulong> MessageSchedule2(Vector256<ulong> left, Vector256<ulong> right);

        [CS2X.Native("cs2x_x86_Sha512_TwoRounds_v256u64_v256u64_v128u64")]
        public static extern Vector256<ulong> TwoRounds(Vector256<ulong> state, Vector256<ulong> other, Vector128<ulong> messageAndConstants);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha512" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-sha512")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sha512_X64_IsSupported")] get; }
        }
    }
}

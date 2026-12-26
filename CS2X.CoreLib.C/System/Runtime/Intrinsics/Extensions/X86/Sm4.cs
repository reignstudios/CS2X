// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>The SM4 instructions. IsSupported is true in a build with "--simd-extension sm4" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-sm4")]
    public abstract class Sm4 : Avx2
    {
        internal Sm4() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sm4_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sm4_KeyExpansion_v128u32_v128u32")]
        public static extern Vector128<uint> KeyExpansion(Vector128<uint> keys, Vector128<uint> constants);

        [CS2X.Native("cs2x_x86_Sm4_KeyExpansion_v256u32_v256u32")]
        public static extern Vector256<uint> KeyExpansion(Vector256<uint> keys, Vector256<uint> constants);

        [CS2X.Native("cs2x_x86_Sm4_FourRounds_v128u32_v128u32")]
        public static extern Vector128<uint> FourRounds(Vector128<uint> state, Vector128<uint> roundKeys);

        [CS2X.Native("cs2x_x86_Sm4_FourRounds_v256u32_v256u32")]
        public static extern Vector256<uint> FourRounds(Vector256<uint> state, Vector256<uint> roundKeys);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sm4" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-sm4")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sm4_X64_IsSupported")] get; }
        }
    }
}

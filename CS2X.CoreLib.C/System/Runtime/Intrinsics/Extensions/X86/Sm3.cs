// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>The SM3 instructions. IsSupported is true in a build with "--simd-extension sm3" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-sm3")]
    public abstract class Sm3 : Avx
    {
        internal Sm3() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sm3_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sm3_MessageSchedule1_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> MessageSchedule1(Vector128<uint> first, Vector128<uint> second, Vector128<uint> third);

        [CS2X.Native("cs2x_x86_Sm3_MessageSchedule2_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> MessageSchedule2(Vector128<uint> first, Vector128<uint> second, Vector128<uint> third);

        [CS2X.Native("cs2x_x86_Sm3_TwoRounds_v128u32_v128u32_v128u32_u8")]
        public static extern Vector128<uint> TwoRounds(Vector128<uint> state, Vector128<uint> other, Vector128<uint> message, [ConstantExpected] byte round);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sm3" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-sm3")]
        public new abstract class X64 : Avx.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sm3_X64_IsSupported")] get; }
        }
    }
}

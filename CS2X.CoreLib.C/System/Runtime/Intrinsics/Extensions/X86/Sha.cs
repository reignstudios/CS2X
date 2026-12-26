// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>The SHA instructions (SHA-1 and SHA-256). IsSupported is true in a build with "--simd-extension sha" (which needs "--simd-level x86-64-v1").</summary>
    [CS2X.NativeFeature("intrinsics-x86-sha")]
    public abstract class Sha : Sse2
    {
        internal Sha() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sha_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sha_Sha1MessageSchedule1_v128u32_v128u32")]
        public static extern Vector128<uint> Sha1MessageSchedule1(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sha_Sha1MessageSchedule2_v128u32_v128u32")]
        public static extern Vector128<uint> Sha1MessageSchedule2(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sha_Sha1NextE_v128u32_v128u32")]
        public static extern Vector128<uint> Sha1NextE(Vector128<uint> state, Vector128<uint> message);

        [CS2X.Native("cs2x_x86_Sha_Sha1FourRounds_v128u32_v128u32_u8")]
        public static extern Vector128<uint> Sha1FourRounds(Vector128<uint> state, Vector128<uint> message, [ConstantExpected] byte function);

        [CS2X.Native("cs2x_x86_Sha_Sha256MessageSchedule1_v128u32_v128u32")]
        public static extern Vector128<uint> Sha256MessageSchedule1(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sha_Sha256MessageSchedule2_v128u32_v128u32")]
        public static extern Vector128<uint> Sha256MessageSchedule2(Vector128<uint> left, Vector128<uint> right);

        [CS2X.Native("cs2x_x86_Sha_Sha256TwoRounds_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> Sha256TwoRounds(Vector128<uint> state, Vector128<uint> other, Vector128<uint> messageAndConstants);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha" (which needs "--simd-level x86-64-v1").</summary>
        [CS2X.NativeFeature("intrinsics-x86-sha")]
        public new abstract class X64 : Sse2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sha_X64_IsSupported")] get; }
        }
    }
}

// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The SHA-256 instructions. IsSupported is true in a build with "--simd-extension sha" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sha256")]
    public abstract class Sha256 : ArmBase
    {
        internal Sha256() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha256_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sha256_HashUpdate1_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> HashUpdate1(Vector128<uint> hash_abcd, Vector128<uint> hash_efgh, Vector128<uint> wk);

        [CS2X.Native("cs2x_arm_Sha256_HashUpdate2_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> HashUpdate2(Vector128<uint> hash_efgh, Vector128<uint> hash_abcd, Vector128<uint> wk);

        [CS2X.Native("cs2x_arm_Sha256_ScheduleUpdate0_v128u32_v128u32")]
        public static extern Vector128<uint> ScheduleUpdate0(Vector128<uint> w0_3, Vector128<uint> w4_7);

        [CS2X.Native("cs2x_arm_Sha256_ScheduleUpdate1_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> ScheduleUpdate1(Vector128<uint> w0_3, Vector128<uint> w8_11, Vector128<uint> w12_15);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-sha256")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha256_Arm64_IsSupported")] get; }
        }
    }
}

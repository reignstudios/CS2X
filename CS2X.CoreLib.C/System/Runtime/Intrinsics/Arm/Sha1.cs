// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The SHA-1 instructions. IsSupported is true in a build with "--simd-extension sha" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sha1")]
    public abstract class Sha1 : ArmBase
    {
        internal Sha1() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha1_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sha1_ScheduleUpdate0_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> ScheduleUpdate0(Vector128<uint> w0_3, Vector128<uint> w4_7, Vector128<uint> w8_11);

        [CS2X.Native("cs2x_arm_Sha1_ScheduleUpdate1_v128u32_v128u32")]
        public static extern Vector128<uint> ScheduleUpdate1(Vector128<uint> tw0_3, Vector128<uint> w12_15);

        [CS2X.Native("cs2x_arm_Sha1_FixedRotate_v64u32")]
        public static extern Vector64<uint> FixedRotate(Vector64<uint> hash_e);

        [CS2X.Native("cs2x_arm_Sha1_HashUpdateChoose_v128u32_v64u32_v128u32")]
        public static extern Vector128<uint> HashUpdateChoose(Vector128<uint> hash_abcd, Vector64<uint> hash_e, Vector128<uint> wk);

        [CS2X.Native("cs2x_arm_Sha1_HashUpdateMajority_v128u32_v64u32_v128u32")]
        public static extern Vector128<uint> HashUpdateMajority(Vector128<uint> hash_abcd, Vector64<uint> hash_e, Vector128<uint> wk);

        [CS2X.Native("cs2x_arm_Sha1_HashUpdateParity_v128u32_v64u32_v128u32")]
        public static extern Vector128<uint> HashUpdateParity(Vector128<uint> hash_abcd, Vector64<uint> hash_e, Vector128<uint> wk);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-sha1")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha1_Arm64_IsSupported")] get; }
        }
    }
}

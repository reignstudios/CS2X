// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The SHA-512 instructions, which a processor has together with those of SHA-3. IsSupported is true in a build with "--simd-extension sha3" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sha512")]
    public abstract class Sha512 : ArmBase
    {
        internal Sha512() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha512_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sha512_HashUpdate1_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> HashUpdate1(Vector128<ulong> hash_ed, Vector128<ulong> hash_gf, Vector128<ulong> kwh_kwh2);

        [CS2X.Native("cs2x_arm_Sha512_HashUpdate2_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> HashUpdate2(Vector128<ulong> sum_ab, Vector128<ulong> hash_c_, Vector128<ulong> hash_ab);

        [CS2X.Native("cs2x_arm_Sha512_ScheduleUpdate0_v128u64_v128u64")]
        public static extern Vector128<ulong> ScheduleUpdate0(Vector128<ulong> w0_1, Vector128<ulong> w2_);

        [CS2X.Native("cs2x_arm_Sha512_ScheduleUpdate1_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> ScheduleUpdate1(Vector128<ulong> s01_s02, Vector128<ulong> w14_15, Vector128<ulong> w9_10);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha3" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-sha512")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha512_Arm64_IsSupported")] get; }
        }
    }
}

// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The SM3 instructions, which a processor has together with those of SM4. IsSupported is true in a build with "--simd-extension sm4" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sm3")]
    public abstract class Sm3 : ArmBase
    {
        internal Sm3() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sm3_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sm3_Ss1_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> Ss1(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c);

        [CS2X.Native("cs2x_arm_Sm3_Tt1A_v128u32_v128u32_v128u32_u8")]
        public static extern Vector128<uint> Tt1A(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Sm3_Tt1B_v128u32_v128u32_v128u32_u8")]
        public static extern Vector128<uint> Tt1B(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Sm3_Tt2A_v128u32_v128u32_v128u32_u8")]
        public static extern Vector128<uint> Tt2A(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Sm3_Tt2B_v128u32_v128u32_v128u32_u8")]
        public static extern Vector128<uint> Tt2B(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Sm3_ScheduleUpdate0_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> ScheduleUpdate0(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c);

        [CS2X.Native("cs2x_arm_Sm3_ScheduleUpdate1_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> ScheduleUpdate1(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sm4" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-sm3")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sm3_Arm64_IsSupported")] get; }
        }
    }
}

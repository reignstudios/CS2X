// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The CRC32 instructions. IsSupported is true in a build with "--simd-extension crc32" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
    [CS2X.NativeFeature("intrinsics-arm-crc32")]
    public abstract class Crc32 : ArmBase
    {
        internal Crc32() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Crc32_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Crc32_ComputeCrc32_u32_u8")]
        public static extern uint ComputeCrc32(uint crc, byte data);

        [CS2X.Native("cs2x_arm_Crc32_ComputeCrc32_u32_u16")]
        public static extern uint ComputeCrc32(uint crc, ushort data);

        [CS2X.Native("cs2x_arm_Crc32_ComputeCrc32_u32_u32")]
        public static extern uint ComputeCrc32(uint crc, uint data);

        [CS2X.Native("cs2x_arm_Crc32_ComputeCrc32C_u32_u8")]
        public static extern uint ComputeCrc32C(uint crc, byte data);

        [CS2X.Native("cs2x_arm_Crc32_ComputeCrc32C_u32_u16")]
        public static extern uint ComputeCrc32C(uint crc, ushort data);

        [CS2X.Native("cs2x_arm_Crc32_ComputeCrc32C_u32_u32")]
        public static extern uint ComputeCrc32C(uint crc, uint data);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension crc32" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        [CS2X.NativeFeature("intrinsics-arm-crc32")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Crc32_Arm64_IsSupported")] get; }

            [CS2X.Native("cs2x_arm_Crc32_Arm64_ComputeCrc32_u32_u64")]
            public static extern uint ComputeCrc32(uint crc, ulong data);

            [CS2X.Native("cs2x_arm_Crc32_Arm64_ComputeCrc32C_u32_u64")]
            public static extern uint ComputeCrc32C(uint crc, ulong data);
        }
    }
}

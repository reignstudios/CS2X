// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>What every ARM64 processor has. IsSupported is true in a build with "--simd-level armv8-a" and up.</summary>
    [CS2X.NativeFeature("intrinsics-arm-armbase")]
    public abstract class ArmBase
    {
        internal ArmBase() { }

        public static extern bool IsSupported { [CS2X.Native("cs2x_arm_ArmBase_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_ArmBase_LeadingZeroCount_i32")]
        public static extern int LeadingZeroCount(int value);

        [CS2X.Native("cs2x_arm_ArmBase_LeadingZeroCount_u32")]
        public static extern int LeadingZeroCount(uint value);

        [CS2X.Native("cs2x_arm_ArmBase_ReverseElementBits_i32")]
        public static extern int ReverseElementBits(int value);

        [CS2X.Native("cs2x_arm_ArmBase_ReverseElementBits_u32")]
        public static extern uint ReverseElementBits(uint value);

        [CS2X.Native("cs2x_arm_ArmBase_Yield")]
        public static extern void Yield();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level armv8-a" and up.</summary>
        [CS2X.NativeFeature("intrinsics-arm-armbase")]
        public abstract class Arm64
        {
            internal Arm64() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_arm_ArmBase_Arm64_IsSupported")] get; }

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_LeadingZeroCount_i64")]
            public static extern int LeadingZeroCount(long value);

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_LeadingZeroCount_u64")]
            public static extern int LeadingZeroCount(ulong value);

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_LeadingSignCount_i32")]
            public static extern int LeadingSignCount(int value);

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_LeadingSignCount_i64")]
            public static extern int LeadingSignCount(long value);

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_ReverseElementBits_i64")]
            public static extern long ReverseElementBits(long value);

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_ReverseElementBits_u64")]
            public static extern ulong ReverseElementBits(ulong value);

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_MultiplyHigh_i64_i64")]
            public static extern long MultiplyHigh(long left, long right);

            [CS2X.Native("cs2x_arm_ArmBase_Arm64_MultiplyHigh_u64_u64")]
            public static extern ulong MultiplyHigh(ulong left, ulong right);
        }
    }
}

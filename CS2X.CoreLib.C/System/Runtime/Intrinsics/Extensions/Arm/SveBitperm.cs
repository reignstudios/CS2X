// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_sve_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The bit permutations of SVE2 (BDEP, BEXT and BGRP). IsSupported is true in a build with "--simd-extension svebitperm" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-svebitperm")]
    public abstract class SveBitperm : ArmBase
    {
        internal SveBitperm() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveBitperm_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_SveBitperm_BitDeposit_vtu8_vtu8")]
        public static extern Vector<byte> BitDeposit(Vector<byte> value, Vector<byte> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitDeposit_vtu16_vtu16")]
        public static extern Vector<ushort> BitDeposit(Vector<ushort> value, Vector<ushort> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitDeposit_vtu32_vtu32")]
        public static extern Vector<uint> BitDeposit(Vector<uint> value, Vector<uint> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitDeposit_vtu64_vtu64")]
        public static extern Vector<ulong> BitDeposit(Vector<ulong> value, Vector<ulong> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitExtract_vtu8_vtu8")]
        public static extern Vector<byte> BitExtract(Vector<byte> value, Vector<byte> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitExtract_vtu16_vtu16")]
        public static extern Vector<ushort> BitExtract(Vector<ushort> value, Vector<ushort> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitExtract_vtu32_vtu32")]
        public static extern Vector<uint> BitExtract(Vector<uint> value, Vector<uint> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitExtract_vtu64_vtu64")]
        public static extern Vector<ulong> BitExtract(Vector<ulong> value, Vector<ulong> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitGroup_vtu8_vtu8")]
        public static extern Vector<byte> BitGroup(Vector<byte> value, Vector<byte> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitGroup_vtu16_vtu16")]
        public static extern Vector<ushort> BitGroup(Vector<ushort> value, Vector<ushort> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitGroup_vtu32_vtu32")]
        public static extern Vector<uint> BitGroup(Vector<uint> value, Vector<uint> mask);

        [CS2X.Native("cs2x_arm_SveBitperm_BitGroup_vtu64_vtu64")]
        public static extern Vector<ulong> BitGroup(Vector<ulong> value, Vector<ulong> mask);

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        [CS2X.NativeFeature("intrinsics-arm-svebitperm")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveBitperm_IsSupported")] get; }
        }
    }
}

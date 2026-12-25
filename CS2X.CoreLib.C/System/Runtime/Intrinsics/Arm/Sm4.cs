// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The SM4 instructions. IsSupported is true in a build with "--simd-extension sm4" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sm4")]
    public abstract class Sm4 : ArmBase
    {
        internal Sm4() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sm4_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sm4_Encode_v128u32_v128u32")]
        public static extern Vector128<uint> Encode(Vector128<uint> value, Vector128<uint> roundKeys);

        [CS2X.Native("cs2x_arm_Sm4_KeyUpdate_v128u32_v128u32")]
        public static extern Vector128<uint> KeyUpdate(Vector128<uint> value, Vector128<uint> constant);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sm4" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-sm4")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sm4_Arm64_IsSupported")] get; }
        }
    }
}

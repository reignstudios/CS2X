// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_sve_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The AES instructions of SVE2. IsSupported is true in a build with "--simd-extension sveaes" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sveaes")]
    public abstract class SveAes : ArmBase
    {
        internal SveAes() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveAes_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_SveAes_Decrypt_vtu8_vtu8")]
        public static extern Vector<byte> Decrypt(Vector<byte> value, Vector<byte> roundKey);

        [CS2X.Native("cs2x_arm_SveAes_Encrypt_vtu8_vtu8")]
        public static extern Vector<byte> Encrypt(Vector<byte> value, Vector<byte> roundKey);

        [CS2X.Native("cs2x_arm_SveAes_InverseMixColumns_vtu8")]
        public static extern Vector<byte> InverseMixColumns(Vector<byte> value);

        [CS2X.Native("cs2x_arm_SveAes_MixColumns_vtu8")]
        public static extern Vector<byte> MixColumns(Vector<byte> value);

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        [CS2X.NativeFeature("intrinsics-arm-sveaes")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveAes_IsSupported")] get; }
        }
    }
}

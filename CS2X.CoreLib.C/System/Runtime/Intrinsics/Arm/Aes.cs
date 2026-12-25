// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The AES instructions and the product of two polynomials of 64 bits. IsSupported is true in a build with "--simd-extension aes" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-aes")]
    public abstract class Aes : ArmBase
    {
        internal Aes() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Aes_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Aes_Decrypt_v128u8_v128u8")]
        public static extern Vector128<byte> Decrypt(Vector128<byte> value, Vector128<byte> roundKey);

        [CS2X.Native("cs2x_arm_Aes_Encrypt_v128u8_v128u8")]
        public static extern Vector128<byte> Encrypt(Vector128<byte> value, Vector128<byte> roundKey);

        [CS2X.Native("cs2x_arm_Aes_InverseMixColumns_v128u8")]
        public static extern Vector128<byte> InverseMixColumns(Vector128<byte> value);

        [CS2X.Native("cs2x_arm_Aes_MixColumns_v128u8")]
        public static extern Vector128<byte> MixColumns(Vector128<byte> value);

        [CS2X.Native("cs2x_arm_Aes_PolynomialMultiplyWideningUpper_v128i64_v128i64")]
        public static extern Vector128<long> PolynomialMultiplyWideningUpper(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_arm_Aes_PolynomialMultiplyWideningUpper_v128u64_v128u64")]
        public static extern Vector128<ulong> PolynomialMultiplyWideningUpper(Vector128<ulong> left, Vector128<ulong> right);

        [CS2X.Native("cs2x_arm_Aes_PolynomialMultiplyWideningLower_v64i64_v64i64")]
        public static extern Vector128<long> PolynomialMultiplyWideningLower(Vector64<long> left, Vector64<long> right);

        [CS2X.Native("cs2x_arm_Aes_PolynomialMultiplyWideningLower_v64u64_v64u64")]
        public static extern Vector128<ulong> PolynomialMultiplyWideningLower(Vector64<ulong> left, Vector64<ulong> right);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension aes" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-aes")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Aes_Arm64_IsSupported")] get; }
        }
    }
}

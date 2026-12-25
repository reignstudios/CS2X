// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AES-NI. IsSupported is true in a build with "--simd-extension aes" (which needs "--simd-level x86-64-v1").</summary>
    [CS2X.NativeFeature("intrinsics-x86-aes")]
    public abstract class Aes : Sse2
    {
        internal Aes() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Aes_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Aes_Decrypt_v128u8_v128u8")]
        public static extern Vector128<byte> Decrypt(Vector128<byte> value, Vector128<byte> roundKey);

        [CS2X.Native("cs2x_x86_Aes_DecryptLast_v128u8_v128u8")]
        public static extern Vector128<byte> DecryptLast(Vector128<byte> value, Vector128<byte> roundKey);

        [CS2X.Native("cs2x_x86_Aes_Encrypt_v128u8_v128u8")]
        public static extern Vector128<byte> Encrypt(Vector128<byte> value, Vector128<byte> roundKey);

        [CS2X.Native("cs2x_x86_Aes_EncryptLast_v128u8_v128u8")]
        public static extern Vector128<byte> EncryptLast(Vector128<byte> value, Vector128<byte> roundKey);

        [CS2X.Native("cs2x_x86_Aes_InverseMixColumns_v128u8")]
        public static extern Vector128<byte> InverseMixColumns(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Aes_KeygenAssist_v128u8_u8")]
        public static extern Vector128<byte> KeygenAssist(Vector128<byte> value, [ConstantExpected] byte control);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension aes" (which needs "--simd-level x86-64-v1").</summary>
        [CS2X.NativeFeature("intrinsics-x86-aes")]
        public new abstract class X64 : Sse2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Aes_X64_IsSupported")] get; }
        }
    }
}

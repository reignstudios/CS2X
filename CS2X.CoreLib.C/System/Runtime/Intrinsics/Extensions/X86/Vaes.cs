// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>VAES: AES-NI on wider registers. IsSupported is true in a build with "--simd-extension vaes" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-vaes")]
    public abstract class Vaes : Avx2
    {
        internal Vaes() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Vaes_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Vaes_Decrypt_v256u8_v256u8")]
        public static extern Vector256<byte> Decrypt(Vector256<byte> value, Vector256<byte> roundKey);

        [CS2X.Native("cs2x_x86_Vaes_DecryptLast_v256u8_v256u8")]
        public static extern Vector256<byte> DecryptLast(Vector256<byte> value, Vector256<byte> roundKey);

        [CS2X.Native("cs2x_x86_Vaes_Encrypt_v256u8_v256u8")]
        public static extern Vector256<byte> Encrypt(Vector256<byte> value, Vector256<byte> roundKey);

        [CS2X.Native("cs2x_x86_Vaes_EncryptLast_v256u8_v256u8")]
        public static extern Vector256<byte> EncryptLast(Vector256<byte> value, Vector256<byte> roundKey);

        /// <summary>The same instructions on vectors of 512 bits. IsSupported is true in a build with "--simd-extension vaes" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-vaes")]
        public abstract class V512
        {
            internal V512() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_Vaes_V512_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Vaes_V512_Decrypt_v512u8_v512u8")]
            public static extern Vector512<byte> Decrypt(Vector512<byte> value, Vector512<byte> roundKey);

            [CS2X.Native("cs2x_x86_Vaes_V512_DecryptLast_v512u8_v512u8")]
            public static extern Vector512<byte> DecryptLast(Vector512<byte> value, Vector512<byte> roundKey);

            [CS2X.Native("cs2x_x86_Vaes_V512_Encrypt_v512u8_v512u8")]
            public static extern Vector512<byte> Encrypt(Vector512<byte> value, Vector512<byte> roundKey);

            [CS2X.Native("cs2x_x86_Vaes_V512_EncryptLast_v512u8_v512u8")]
            public static extern Vector512<byte> EncryptLast(Vector512<byte> value, Vector512<byte> roundKey);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension vaes" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-vaes")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Vaes_X64_IsSupported")] get; }
        }
    }
}

// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>GFNI. IsSupported is true in a build with "--simd-extension gfni" (which needs "--simd-level x86-64-v2").</summary>
    [CS2X.NativeFeature("intrinsics-x86-gfni")]
    public abstract class Gfni : Sse41
    {
        internal Gfni() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Gfni_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Gfni_GaloisFieldAffineTransform_v128u8_v128u8_u8")]
        public static extern Vector128<byte> GaloisFieldAffineTransform(Vector128<byte> x, Vector128<byte> a, [ConstantExpected] byte b);

        [CS2X.Native("cs2x_x86_Gfni_GaloisFieldAffineTransformInverse_v128u8_v128u8_u8")]
        public static extern Vector128<byte> GaloisFieldAffineTransformInverse(Vector128<byte> x, Vector128<byte> a, [ConstantExpected] byte b);

        [CS2X.Native("cs2x_x86_Gfni_GaloisFieldMultiply_v128u8_v128u8")]
        public static extern Vector128<byte> GaloisFieldMultiply(Vector128<byte> left, Vector128<byte> right);

        /// <summary>The same instructions on vectors of 256 bits. IsSupported is true in a build with "--simd-extension gfni" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-gfni")]
        public abstract class V256
        {
            internal V256() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_Gfni_V256_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Gfni_V256_GaloisFieldAffineTransform_v256u8_v256u8_u8")]
            public static extern Vector256<byte> GaloisFieldAffineTransform(Vector256<byte> x, Vector256<byte> a, [ConstantExpected] byte b);

            [CS2X.Native("cs2x_x86_Gfni_V256_GaloisFieldAffineTransformInverse_v256u8_v256u8_u8")]
            public static extern Vector256<byte> GaloisFieldAffineTransformInverse(Vector256<byte> x, Vector256<byte> a, [ConstantExpected] byte b);

            [CS2X.Native("cs2x_x86_Gfni_V256_GaloisFieldMultiply_v256u8_v256u8")]
            public static extern Vector256<byte> GaloisFieldMultiply(Vector256<byte> left, Vector256<byte> right);
        }

        /// <summary>The same instructions on vectors of 512 bits. IsSupported is true in a build with "--simd-extension gfni" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-gfni")]
        public abstract class V512
        {
            internal V512() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_Gfni_V512_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Gfni_V512_GaloisFieldAffineTransform_v512u8_v512u8_u8")]
            public static extern Vector512<byte> GaloisFieldAffineTransform(Vector512<byte> x, Vector512<byte> a, [ConstantExpected] byte b);

            [CS2X.Native("cs2x_x86_Gfni_V512_GaloisFieldAffineTransformInverse_v512u8_v512u8_u8")]
            public static extern Vector512<byte> GaloisFieldAffineTransformInverse(Vector512<byte> x, Vector512<byte> a, [ConstantExpected] byte b);

            [CS2X.Native("cs2x_x86_Gfni_V512_GaloisFieldMultiply_v512u8_v512u8")]
            public static extern Vector512<byte> GaloisFieldMultiply(Vector512<byte> left, Vector512<byte> right);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension gfni" (which needs "--simd-level x86-64-v2").</summary>
        [CS2X.NativeFeature("intrinsics-x86-gfni")]
        public new abstract class X64 : Sse41.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Gfni_X64_IsSupported")] get; }
        }
    }
}

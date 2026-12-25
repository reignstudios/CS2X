// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>PCLMULQDQ. IsSupported is true in a build with "--simd-extension pclmulqdq" (which needs "--simd-level x86-64-v1").</summary>
    [CS2X.NativeFeature("intrinsics-x86-pclmulqdq")]
    public abstract class Pclmulqdq : Sse2
    {
        internal Pclmulqdq() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Pclmulqdq_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Pclmulqdq_CarrylessMultiply_v128i64_v128i64_u8")]
        public static extern Vector128<long> CarrylessMultiply(Vector128<long> left, Vector128<long> right, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Pclmulqdq_CarrylessMultiply_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> CarrylessMultiply(Vector128<ulong> left, Vector128<ulong> right, [ConstantExpected] byte control);

        /// <summary>The same instructions on vectors of 256 bits. IsSupported is true in a build with "--simd-extension vpclmulqdq" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-pclmulqdq")]
        public abstract class V256
        {
            internal V256() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_Pclmulqdq_V256_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Pclmulqdq_V256_CarrylessMultiply_v256i64_v256i64_u8")]
            public static extern Vector256<long> CarrylessMultiply(Vector256<long> left, Vector256<long> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Pclmulqdq_V256_CarrylessMultiply_v256u64_v256u64_u8")]
            public static extern Vector256<ulong> CarrylessMultiply(Vector256<ulong> left, Vector256<ulong> right, [ConstantExpected] byte control);
        }

        /// <summary>The same instructions on vectors of 512 bits. IsSupported is true in a build with "--simd-extension vpclmulqdq" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-pclmulqdq")]
        public abstract class V512
        {
            internal V512() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_Pclmulqdq_V512_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Pclmulqdq_V512_CarrylessMultiply_v512i64_v512i64_u8")]
            public static extern Vector512<long> CarrylessMultiply(Vector512<long> left, Vector512<long> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Pclmulqdq_V512_CarrylessMultiply_v512u64_v512u64_u8")]
            public static extern Vector512<ulong> CarrylessMultiply(Vector512<ulong> left, Vector512<ulong> right, [ConstantExpected] byte control);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension pclmulqdq" (which needs "--simd-level x86-64-v1").</summary>
        [CS2X.NativeFeature("intrinsics-x86-pclmulqdq")]
        public new abstract class X64 : Sse2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Pclmulqdq_X64_IsSupported")] get; }
        }
    }
}

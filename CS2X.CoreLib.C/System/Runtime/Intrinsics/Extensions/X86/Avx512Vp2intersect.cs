// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>AVX-512 VP2INTERSECT. IsSupported is true in a build with "--simd-extension avx512vp2intersect" (which needs "--simd-level x86-64-v4").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512vp2intersect")]
    public abstract class Avx512Vp2intersect : Avx512F
    {
        internal Avx512Vp2intersect() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512i32_v512i32")]
        private static extern Vector512<int> IntersectLeft(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectRight_v512i32_v512i32")]
        private static extern Vector512<int> IntersectRight(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512u32_v512u32")]
        private static extern Vector512<uint> IntersectLeft(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectRight_v512u32_v512u32")]
        private static extern Vector512<uint> IntersectRight(Vector512<uint> left, Vector512<uint> right);

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512i64_v512i64")]
        private static extern Vector512<long> IntersectLeft(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectRight_v512i64_v512i64")]
        private static extern Vector512<long> IntersectRight(Vector512<long> left, Vector512<long> right);

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectLeft_v512u64_v512u64")]
        private static extern Vector512<ulong> IntersectLeft(Vector512<ulong> left, Vector512<ulong> right);

        [CS2X.Native("cs2x_x86_Avx512Vp2intersect_IntersectRight_v512u64_v512u64")]
        private static extern Vector512<ulong> IntersectRight(Vector512<ulong> left, Vector512<ulong> right);

        public static (Vector512<int> Left, Vector512<int> Right) Intersect(Vector512<int> left, Vector512<int> right)
        {
            return (IntersectLeft(left, right), IntersectRight(left, right));
        }

        public static (Vector512<uint> Left, Vector512<uint> Right) Intersect(Vector512<uint> left, Vector512<uint> right)
        {
            return (IntersectLeft(left, right), IntersectRight(left, right));
        }

        public static (Vector512<long> Left, Vector512<long> Right) Intersect(Vector512<long> left, Vector512<long> right)
        {
            return (IntersectLeft(left, right), IntersectRight(left, right));
        }

        public static (Vector512<ulong> Left, Vector512<ulong> Right) Intersect(Vector512<ulong> left, Vector512<ulong> right)
        {
            return (IntersectLeft(left, right), IntersectRight(left, right));
        }

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512vp2intersect" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vp2intersect")]
        public new abstract class VL : Avx512F.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128i32_v128i32")]
            private static extern Vector128<int> IntersectLeft(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128i32_v128i32")]
            private static extern Vector128<int> IntersectRight(Vector128<int> left, Vector128<int> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128u32_v128u32")]
            private static extern Vector128<uint> IntersectLeft(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128u32_v128u32")]
            private static extern Vector128<uint> IntersectRight(Vector128<uint> left, Vector128<uint> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128i64_v128i64")]
            private static extern Vector128<long> IntersectLeft(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128i64_v128i64")]
            private static extern Vector128<long> IntersectRight(Vector128<long> left, Vector128<long> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v128u64_v128u64")]
            private static extern Vector128<ulong> IntersectLeft(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v128u64_v128u64")]
            private static extern Vector128<ulong> IntersectRight(Vector128<ulong> left, Vector128<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256i32_v256i32")]
            private static extern Vector256<int> IntersectLeft(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256i32_v256i32")]
            private static extern Vector256<int> IntersectRight(Vector256<int> left, Vector256<int> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256u32_v256u32")]
            private static extern Vector256<uint> IntersectLeft(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256u32_v256u32")]
            private static extern Vector256<uint> IntersectRight(Vector256<uint> left, Vector256<uint> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256i64_v256i64")]
            private static extern Vector256<long> IntersectLeft(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256i64_v256i64")]
            private static extern Vector256<long> IntersectRight(Vector256<long> left, Vector256<long> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectLeft_v256u64_v256u64")]
            private static extern Vector256<ulong> IntersectLeft(Vector256<ulong> left, Vector256<ulong> right);

            [CS2X.Native("cs2x_x86_Avx512Vp2intersect_VL_IntersectRight_v256u64_v256u64")]
            private static extern Vector256<ulong> IntersectRight(Vector256<ulong> left, Vector256<ulong> right);

            public static (Vector128<int> Left, Vector128<int> Right) Intersect(Vector128<int> left, Vector128<int> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }

            public static (Vector128<uint> Left, Vector128<uint> Right) Intersect(Vector128<uint> left, Vector128<uint> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }

            public static (Vector128<long> Left, Vector128<long> Right) Intersect(Vector128<long> left, Vector128<long> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }

            public static (Vector128<ulong> Left, Vector128<ulong> Right) Intersect(Vector128<ulong> left, Vector128<ulong> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }

            public static (Vector256<int> Left, Vector256<int> Right) Intersect(Vector256<int> left, Vector256<int> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }

            public static (Vector256<uint> Left, Vector256<uint> Right) Intersect(Vector256<uint> left, Vector256<uint> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }

            public static (Vector256<long> Left, Vector256<long> Right) Intersect(Vector256<long> left, Vector256<long> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }

            public static (Vector256<ulong> Left, Vector256<ulong> Right) Intersect(Vector256<ulong> left, Vector256<ulong> right)
            {
                return (IntersectLeft(left, right), IntersectRight(left, right));
            }
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512vp2intersect" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512vp2intersect")]
        public new abstract class X64 : Avx512F.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Vp2intersect_X64_IsSupported")] get; }
        }
    }
}

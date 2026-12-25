// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-512 CD. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512cd")]
    public abstract class Avx512CD : Avx512F
    {
        internal Avx512CD() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512CD_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512CD_LeadingZeroCount_v512i32")]
        public static extern Vector512<int> LeadingZeroCount(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512CD_LeadingZeroCount_v512u32")]
        public static extern Vector512<uint> LeadingZeroCount(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512CD_LeadingZeroCount_v512i64")]
        public static extern Vector512<long> LeadingZeroCount(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512CD_LeadingZeroCount_v512u64")]
        public static extern Vector512<ulong> LeadingZeroCount(Vector512<ulong> value);

        [CS2X.Native("cs2x_x86_Avx512CD_DetectConflicts_v512i32")]
        public static extern Vector512<int> DetectConflicts(Vector512<int> value);

        [CS2X.Native("cs2x_x86_Avx512CD_DetectConflicts_v512u32")]
        public static extern Vector512<uint> DetectConflicts(Vector512<uint> value);

        [CS2X.Native("cs2x_x86_Avx512CD_DetectConflicts_v512i64")]
        public static extern Vector512<long> DetectConflicts(Vector512<long> value);

        [CS2X.Native("cs2x_x86_Avx512CD_DetectConflicts_v512u64")]
        public static extern Vector512<ulong> DetectConflicts(Vector512<ulong> value);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512cd")]
        public new abstract class VL : Avx512F.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512CD_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v256i32")]
            public static extern Vector256<int> LeadingZeroCount(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v256u32")]
            public static extern Vector256<uint> LeadingZeroCount(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v256i64")]
            public static extern Vector256<long> LeadingZeroCount(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v256u64")]
            public static extern Vector256<ulong> LeadingZeroCount(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v256i32")]
            public static extern Vector256<int> DetectConflicts(Vector256<int> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v256u32")]
            public static extern Vector256<uint> DetectConflicts(Vector256<uint> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v256i64")]
            public static extern Vector256<long> DetectConflicts(Vector256<long> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v256u64")]
            public static extern Vector256<ulong> DetectConflicts(Vector256<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v128i32")]
            public static extern Vector128<int> LeadingZeroCount(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v128u32")]
            public static extern Vector128<uint> LeadingZeroCount(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v128i64")]
            public static extern Vector128<long> LeadingZeroCount(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_LeadingZeroCount_v128u64")]
            public static extern Vector128<ulong> LeadingZeroCount(Vector128<ulong> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v128i32")]
            public static extern Vector128<int> DetectConflicts(Vector128<int> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v128u32")]
            public static extern Vector128<uint> DetectConflicts(Vector128<uint> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v128i64")]
            public static extern Vector128<long> DetectConflicts(Vector128<long> value);

            [CS2X.Native("cs2x_x86_Avx512CD_VL_DetectConflicts_v128u64")]
            public static extern Vector128<ulong> DetectConflicts(Vector128<ulong> value);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512cd")]
        public new abstract class X64 : Avx512F.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512CD_X64_IsSupported")] get; }
        }
    }
}

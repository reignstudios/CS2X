// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>SSE4.2. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-sse42")]
    public abstract class Sse42 : Sse41
    {
        internal Sse42() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse42_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sse42_CompareGreaterThan_v128i64_v128i64")]
        public static extern Vector128<long> CompareGreaterThan(Vector128<long> left, Vector128<long> right);

        [CS2X.Native("cs2x_x86_Sse42_Crc32_u32_u8")]
        public static extern uint Crc32(uint crc, byte data);

        [CS2X.Native("cs2x_x86_Sse42_Crc32_u32_u16")]
        public static extern uint Crc32(uint crc, ushort data);

        [CS2X.Native("cs2x_x86_Sse42_Crc32_u32_u32")]
        public static extern uint Crc32(uint crc, uint data);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-sse42")]
        public new abstract class X64 : Sse41.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse42_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Sse42_X64_Crc32_u64_u64")]
            public static extern ulong Crc32(ulong crc, ulong data);
        }
    }
}

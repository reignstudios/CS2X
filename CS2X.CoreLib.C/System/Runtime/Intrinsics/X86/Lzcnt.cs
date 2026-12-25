// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>LZCNT. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-lzcnt")]
    public abstract class Lzcnt : X86Base
    {
        internal Lzcnt() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Lzcnt_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Lzcnt_LeadingZeroCount_u32")]
        public static extern uint LeadingZeroCount(uint value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-lzcnt")]
        public new abstract class X64 : X86Base.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Lzcnt_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Lzcnt_X64_LeadingZeroCount_u64")]
            public static extern ulong LeadingZeroCount(ulong value);
        }
    }
}

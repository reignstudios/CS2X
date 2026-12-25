// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>SERIALIZE. IsSupported is true in a build with "--simd-extension serialize" (which needs "--simd-level x86-64-v1").</summary>
    [CS2X.NativeFeature("intrinsics-x86-x86serialize")]
    public abstract class X86Serialize : X86Base
    {
        internal X86Serialize() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_X86Serialize_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_X86Serialize_Serialize")]
        public static extern void Serialize();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension serialize" (which needs "--simd-level x86-64-v1").</summary>
        [CS2X.NativeFeature("intrinsics-x86-x86serialize")]
        public new abstract class X64 : X86Base.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_X86Serialize_X64_IsSupported")] get; }
        }
    }
}

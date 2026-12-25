// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>BMI2. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-bmi2")]
    public abstract class Bmi2 : X86Base
    {
        internal Bmi2() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Bmi2_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Bmi2_ZeroHighBits_u32_u32")]
        public static extern uint ZeroHighBits(uint value, uint index);

        [CS2X.Native("cs2x_x86_Bmi2_ParallelBitDeposit_u32_u32")]
        public static extern uint ParallelBitDeposit(uint value, uint mask);

        [CS2X.Native("cs2x_x86_Bmi2_ParallelBitExtract_u32_u32")]
        public static extern uint ParallelBitExtract(uint value, uint mask);

        /// <summary>The upper half of the product of two numbers (MULX). The form of .NET that also writes the lower half takes a pointer, which CS2X does not have.</summary>
        [CS2X.Native("cs2x_x86_Bmi2_MultiplyNoFlags_u32_u32")]
        public static extern uint MultiplyNoFlags(uint left, uint right);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-bmi2")]
        public new abstract class X64 : X86Base.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Bmi2_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Bmi2_X64_ZeroHighBits_u64_u64")]
            public static extern ulong ZeroHighBits(ulong value, ulong index);

            [CS2X.Native("cs2x_x86_Bmi2_X64_ParallelBitDeposit_u64_u64")]
            public static extern ulong ParallelBitDeposit(ulong value, ulong mask);

            [CS2X.Native("cs2x_x86_Bmi2_X64_ParallelBitExtract_u64_u64")]
            public static extern ulong ParallelBitExtract(ulong value, ulong mask);

            /// <summary>The upper half of the product of two numbers (MULX).</summary>
            [CS2X.Native("cs2x_x86_Bmi2_X64_MultiplyNoFlags_u64_u64")]
            public static extern ulong MultiplyNoFlags(ulong left, ulong right);
        }
    }
}

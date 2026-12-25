// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>BMI1. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-bmi1")]
    public abstract class Bmi1 : X86Base
    {
        internal Bmi1() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Bmi1_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Bmi1_AndNot_u32_u32")]
        public static extern uint AndNot(uint left, uint right);

        [CS2X.Native("cs2x_x86_Bmi1_BitFieldExtract_u32_u8_u8")]
        public static extern uint BitFieldExtract(uint value, byte start, byte length);

        [CS2X.Native("cs2x_x86_Bmi1_ExtractLowestSetBit_u32")]
        public static extern uint ExtractLowestSetBit(uint value);

        [CS2X.Native("cs2x_x86_Bmi1_GetMaskUpToLowestSetBit_u32")]
        public static extern uint GetMaskUpToLowestSetBit(uint value);

        [CS2X.Native("cs2x_x86_Bmi1_ResetLowestSetBit_u32")]
        public static extern uint ResetLowestSetBit(uint value);

        [CS2X.Native("cs2x_x86_Bmi1_TrailingZeroCount_u32")]
        public static extern uint TrailingZeroCount(uint value);

        public static uint BitFieldExtract(uint value, ushort control)
        {
            return BitFieldExtract(value, (byte)control, (byte)(control >> 8));
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-bmi1")]
        public new abstract class X64 : X86Base.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Bmi1_X64_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Bmi1_X64_AndNot_u64_u64")]
            public static extern ulong AndNot(ulong left, ulong right);

            [CS2X.Native("cs2x_x86_Bmi1_X64_BitFieldExtract_u64_u8_u8")]
            public static extern ulong BitFieldExtract(ulong value, byte start, byte length);

            [CS2X.Native("cs2x_x86_Bmi1_X64_ExtractLowestSetBit_u64")]
            public static extern ulong ExtractLowestSetBit(ulong value);

            [CS2X.Native("cs2x_x86_Bmi1_X64_GetMaskUpToLowestSetBit_u64")]
            public static extern ulong GetMaskUpToLowestSetBit(ulong value);

            [CS2X.Native("cs2x_x86_Bmi1_X64_ResetLowestSetBit_u64")]
            public static extern ulong ResetLowestSetBit(ulong value);

            [CS2X.Native("cs2x_x86_Bmi1_X64_TrailingZeroCount_u64")]
            public static extern ulong TrailingZeroCount(ulong value);

            public static ulong BitFieldExtract(ulong value, ushort control)
            {
                return BitFieldExtract(value, (byte)control, (byte)(control >> 8));
            }
        }
    }
}

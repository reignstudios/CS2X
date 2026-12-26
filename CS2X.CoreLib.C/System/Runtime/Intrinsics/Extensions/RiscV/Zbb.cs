// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function it names in Native/cs2x_intrinsics_riscv.h, which is one instruction in a build that
// has the extension. A change is made in the generator's output by hand, here and in the header, or by
// writing such a generator again (AGENTS.md, "Vectors and SIMD").

namespace System.Runtime.Intrinsics.Extensions.RiscV
{
    /// <summary>The basic bit manipulation instructions of RISC-V (Zbb). IsSupported is true in a build with "--simd-extension zbb" (which needs "--simd-level rv64gcv").</summary>
    [CS2X.NativeFeature("intrinsics-riscv-zbb")]
    public abstract class Zbb
    {
        internal Zbb() { }

        public static extern bool IsSupported { [CS2X.Native("cs2x_riscv_Zbb_IsSupported")] get; }

        [CS2X.Native("cs2x_riscv_Zbb_AndNot_u64_u64")]
        public static extern ulong AndNot(ulong value, ulong mask);

        [CS2X.Native("cs2x_riscv_Zbb_OrNot_u64_u64")]
        public static extern ulong OrNot(ulong value, ulong mask);

        [CS2X.Native("cs2x_riscv_Zbb_XorNot_u64_u64")]
        public static extern ulong XorNot(ulong left, ulong right);

        [CS2X.Native("cs2x_riscv_Zbb_LeadingZeroCount_u64")]
        public static extern int LeadingZeroCount(ulong value);

        [CS2X.Native("cs2x_riscv_Zbb_LeadingZeroCount_u32")]
        public static extern int LeadingZeroCount(uint value);

        [CS2X.Native("cs2x_riscv_Zbb_TrailingZeroCount_u64")]
        public static extern int TrailingZeroCount(ulong value);

        [CS2X.Native("cs2x_riscv_Zbb_TrailingZeroCount_u32")]
        public static extern int TrailingZeroCount(uint value);

        [CS2X.Native("cs2x_riscv_Zbb_PopCount_u64")]
        public static extern int PopCount(ulong value);

        [CS2X.Native("cs2x_riscv_Zbb_PopCount_u32")]
        public static extern int PopCount(uint value);

        [CS2X.Native("cs2x_riscv_Zbb_Max_i64_i64")]
        public static extern long Max(long left, long right);

        [CS2X.Native("cs2x_riscv_Zbb_Max_u64_u64")]
        public static extern ulong Max(ulong left, ulong right);

        [CS2X.Native("cs2x_riscv_Zbb_Min_i64_i64")]
        public static extern long Min(long left, long right);

        [CS2X.Native("cs2x_riscv_Zbb_Min_u64_u64")]
        public static extern ulong Min(ulong left, ulong right);

        [CS2X.Native("cs2x_riscv_Zbb_SignExtendByte_u64")]
        public static extern long SignExtendByte(ulong value);

        [CS2X.Native("cs2x_riscv_Zbb_SignExtendHalfword_u64")]
        public static extern long SignExtendHalfword(ulong value);

        [CS2X.Native("cs2x_riscv_Zbb_ZeroExtendHalfword_u64")]
        public static extern ulong ZeroExtendHalfword(ulong value);

        [CS2X.Native("cs2x_riscv_Zbb_RotateLeft_u64_i32")]
        public static extern ulong RotateLeft(ulong value, int count);

        [CS2X.Native("cs2x_riscv_Zbb_RotateLeft_u32_i32")]
        public static extern uint RotateLeft(uint value, int count);

        [CS2X.Native("cs2x_riscv_Zbb_RotateRight_u64_i32")]
        public static extern ulong RotateRight(ulong value, int count);

        [CS2X.Native("cs2x_riscv_Zbb_RotateRight_u32_i32")]
        public static extern uint RotateRight(uint value, int count);

        [CS2X.Native("cs2x_riscv_Zbb_OrCombineBytes_u64")]
        public static extern ulong OrCombineBytes(ulong value);

        [CS2X.Native("cs2x_riscv_Zbb_ReverseBytes_u64")]
        public static extern ulong ReverseBytes(ulong value);
    }
}

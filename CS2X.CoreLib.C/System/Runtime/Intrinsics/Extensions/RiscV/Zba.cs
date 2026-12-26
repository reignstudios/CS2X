// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function it names in Native/cs2x_intrinsics_riscv.h, which is one instruction in a build that
// has the extension. A change is made in the generator's output by hand, here and in the header, or by
// writing such a generator again (AGENTS.md, "Vectors and SIMD").

namespace System.Runtime.Intrinsics.Extensions.RiscV
{
    /// <summary>The address generation instructions of RISC-V (Zba): shifts that add. IsSupported is true in a build with "--simd-extension zba" (which needs "--simd-level rv64gcv").</summary>
    [CS2X.NativeFeature("intrinsics-riscv-zba")]
    public abstract class Zba
    {
        internal Zba() { }

        public static extern bool IsSupported { [CS2X.Native("cs2x_riscv_Zba_IsSupported")] get; }

        [CS2X.Native("cs2x_riscv_Zba_ShiftLeft1Add_u64_u64")]
        public static extern ulong ShiftLeft1Add(ulong value, ulong addend);

        [CS2X.Native("cs2x_riscv_Zba_ShiftLeft2Add_u64_u64")]
        public static extern ulong ShiftLeft2Add(ulong value, ulong addend);

        [CS2X.Native("cs2x_riscv_Zba_ShiftLeft3Add_u64_u64")]
        public static extern ulong ShiftLeft3Add(ulong value, ulong addend);

        [CS2X.Native("cs2x_riscv_Zba_AddUnsignedWord_u32_u64")]
        public static extern ulong AddUnsignedWord(uint value, ulong addend);

        [CS2X.Native("cs2x_riscv_Zba_ShiftLeft1AddUnsignedWord_u32_u64")]
        public static extern ulong ShiftLeft1AddUnsignedWord(uint value, ulong addend);

        [CS2X.Native("cs2x_riscv_Zba_ShiftLeft2AddUnsignedWord_u32_u64")]
        public static extern ulong ShiftLeft2AddUnsignedWord(uint value, ulong addend);

        [CS2X.Native("cs2x_riscv_Zba_ShiftLeft3AddUnsignedWord_u32_u64")]
        public static extern ulong ShiftLeft3AddUnsignedWord(uint value, ulong addend);

        [CS2X.Native("cs2x_riscv_Zba_ShiftLeftUnsignedWord_u32_i32")]
        public static extern ulong ShiftLeftUnsignedWord(uint value, int count);
    }
}

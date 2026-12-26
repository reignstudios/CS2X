// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function it names in Native/cs2x_intrinsics_riscv.h, which is one instruction in a build that
// has the extension. A change is made in the generator's output by hand, here and in the header, or by
// writing such a generator again (AGENTS.md, "Vectors and SIMD").

namespace System.Runtime.Intrinsics.Extensions.RiscV
{
    /// <summary>The carry-less multiplications of RISC-V (Zbc). IsSupported is true in a build with "--simd-extension zbc" (which needs "--simd-level rv64gcv").</summary>
    [CS2X.NativeFeature("intrinsics-riscv-zbc")]
    public abstract class Zbc
    {
        internal Zbc() { }

        public static extern bool IsSupported { [CS2X.Native("cs2x_riscv_Zbc_IsSupported")] get; }

        [CS2X.Native("cs2x_riscv_Zbc_CarrylessMultiplyLow_u64_u64")]
        public static extern ulong CarrylessMultiplyLow(ulong left, ulong right);

        [CS2X.Native("cs2x_riscv_Zbc_CarrylessMultiplyHigh_u64_u64")]
        public static extern ulong CarrylessMultiplyHigh(ulong left, ulong right);

        [CS2X.Native("cs2x_riscv_Zbc_CarrylessMultiplyReversed_u64_u64")]
        public static extern ulong CarrylessMultiplyReversed(ulong left, ulong right);
    }
}

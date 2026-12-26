// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function it names in Native/cs2x_intrinsics_riscv.h, which is one instruction in a build that
// has the extension. A change is made in the generator's output by hand, here and in the header, or by
// writing such a generator again (AGENTS.md, "Vectors and SIMD").

namespace System.Runtime.Intrinsics.Extensions.RiscV
{
    /// <summary>The single bit instructions of RISC-V (Zbs). IsSupported is true in a build with "--simd-extension zbs" (which needs "--simd-level rv64gcv").</summary>
    [CS2X.NativeFeature("intrinsics-riscv-zbs")]
    public abstract class Zbs
    {
        internal Zbs() { }

        public static extern bool IsSupported { [CS2X.Native("cs2x_riscv_Zbs_IsSupported")] get; }

        [CS2X.Native("cs2x_riscv_Zbs_BitClear_u64_i32")]
        public static extern ulong BitClear(ulong value, int index);

        [CS2X.Native("cs2x_riscv_Zbs_BitExtract_u64_i32")]
        public static extern ulong BitExtract(ulong value, int index);

        [CS2X.Native("cs2x_riscv_Zbs_BitInvert_u64_i32")]
        public static extern ulong BitInvert(ulong value, int index);

        [CS2X.Native("cs2x_riscv_Zbs_BitSet_u64_i32")]
        public static extern ulong BitSet(ulong value, int index);
    }
}

// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>What every x64 processor has. IsSupported is true in a build with "--simd-level x86-64-v1" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-x86base")]
    public abstract class X86Base
    {
        internal X86Base() { }

        public static extern bool IsSupported { [CS2X.Native("cs2x_x86_X86Base_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_X86Base_Pause")]
        public static extern void Pause();

        /// <summary>What the processor says about itself: the four registers of CPUID for a function and a sub function.</summary>
        public static (int Eax, int Ebx, int Ecx, int Edx) CpuId(int functionId, int subFunctionId)
        {
            return (CpuIdRegister(functionId, subFunctionId, 0), CpuIdRegister(functionId, subFunctionId, 1), CpuIdRegister(functionId, subFunctionId, 2), CpuIdRegister(functionId, subFunctionId, 3));
        }

        [CS2X.Native("cs2x_x86_X86Base_CpuIdRegister")]
        private static extern int CpuIdRegister(int functionId, int subFunctionId, int register);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v1" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-x86base")]
        public abstract class X64
        {
            internal X64() { }

            public static extern bool IsSupported { [CS2X.Native("cs2x_x86_X86Base_X64_IsSupported")] get; }
        }
    }
}

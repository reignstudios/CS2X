// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of Native/cs2x_intrinsics_arm_sve.h it names, which is one instruction of SVE. A change is made in
// the generator's output by hand, here and in the header, or by writing such a generator again (AGENTS.md,
// "Vectors and SIMD"). The methods of .NET that take a pointer or read memory at addresses are not here: CS2X
// has no pointers.
//
// A vector is a Vector<T>, which has 128 bits in a program with SVE: the program is built for registers of
// that width and asks the system for it when it starts. A mask is a vector too, as in .NET: an element with
// any bit set is true, and a method that returns a mask sets all bits of its true elements. An immediate
// operand is a number like any other here, and a method throws ArgumentOutOfRangeException outside its range.

using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The SHA-3 instruction of SVE2 (RAX1). IsSupported is true in a build with "--simd-extension svesha3" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-svesha3")]
    public abstract class SveSha3 : ArmBase
    {
        internal SveSha3() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveSha3_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_SveSha3_BitwiseRotateLeftBy1AndXor_vti64_vti64")]
        public static extern Vector<long> BitwiseRotateLeftBy1AndXor(Vector<long> xor, Vector<long> rol1);

        [CS2X.Native("cs2x_arm_SveSha3_BitwiseRotateLeftBy1AndXor_vtu64_vtu64")]
        public static extern Vector<ulong> BitwiseRotateLeftBy1AndXor(Vector<ulong> xor, Vector<ulong> rol1);
    }
}

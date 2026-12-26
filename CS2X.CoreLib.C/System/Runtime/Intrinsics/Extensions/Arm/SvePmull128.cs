// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_sve_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The product of two polynomials of 64 bits of SVE2 (PMULLB and PMULLT with a result of 128 bits). IsSupported is true in a build with "--simd-extension svepmull128" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-svepmull128")]
    public abstract class SvePmull128 : ArmBase
    {
        internal SvePmull128() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SvePmull128_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_SvePmull128_PolynomialMultiplyWideningEven_vtu64_vtu64")]
        public static extern Vector<ulong> PolynomialMultiplyWideningEven(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_SvePmull128_PolynomialMultiplyWideningOdd_vtu64_vtu64")]
        public static extern Vector<ulong> PolynomialMultiplyWideningOdd(Vector<ulong> left, Vector<ulong> right);

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        [CS2X.NativeFeature("intrinsics-arm-svepmull128")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SvePmull128_IsSupported")] get; }
        }
    }
}

// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The conversion of a double to a number of 32 bits as JavaScript does it (FEAT_JSCVT: FJCVTZS). IsSupported is true in a build with "--simd-extension jscvt" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
    [CS2X.NativeFeature("intrinsics-arm-jscvt")]
    public abstract class Jscvt : ArmBase
    {
        internal Jscvt() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Jscvt_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Jscvt_ConvertToInt32JavaScript_f64")]
        public static extern int ConvertToInt32JavaScript(double value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension jscvt" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        [CS2X.NativeFeature("intrinsics-arm-jscvt")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Jscvt_Arm64_IsSupported")] get; }
        }
    }
}

// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The minimum and maximum of absolute values (FEAT_FAMINMAX: FAMIN and FAMAX). IsSupported is true in a build with "--simd-extension faminmax" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-faminmax")]
    public abstract class Faminmax : AdvSimd
    {
        internal Faminmax() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Faminmax_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Faminmax_AbsoluteMax_v128f32_v128f32")]
        public static extern Vector128<float> AbsoluteMax(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Faminmax_AbsoluteMin_v128f32_v128f32")]
        public static extern Vector128<float> AbsoluteMin(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Faminmax_AbsoluteMax_v128f64_v128f64")]
        public static extern Vector128<double> AbsoluteMax(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Faminmax_AbsoluteMin_v128f64_v128f64")]
        public static extern Vector128<double> AbsoluteMin(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Faminmax_AbsoluteMax_v64f32_v64f32")]
        public static extern Vector64<float> AbsoluteMax(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_Faminmax_AbsoluteMin_v64f32_v64f32")]
        public static extern Vector64<float> AbsoluteMin(Vector64<float> left, Vector64<float> right);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension faminmax" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-faminmax")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Faminmax_Arm64_IsSupported")] get; }
        }
    }
}

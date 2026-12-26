// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The rounding to a whole number that fits 32 or 64 bits (FEAT_FRINTTS: FRINT32X, FRINT32Z, FRINT64X and FRINT64Z). IsSupported is true in a build with "--simd-extension frintts" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
    [CS2X.NativeFeature("intrinsics-arm-frintts")]
    public abstract class Frintts : AdvSimd
    {
        internal Frintts() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Frintts_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32_v128f32")]
        public static extern Vector128<float> RoundToInt32(Vector128<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32_v128f64")]
        public static extern Vector128<double> RoundToInt32(Vector128<double> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32_v64f32")]
        public static extern Vector64<float> RoundToInt32(Vector64<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32_f32")]
        public static extern float RoundToInt32(float value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32_f64")]
        public static extern double RoundToInt32(double value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32TowardZero_v128f32")]
        public static extern Vector128<float> RoundToInt32TowardZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32TowardZero_v128f64")]
        public static extern Vector128<double> RoundToInt32TowardZero(Vector128<double> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32TowardZero_v64f32")]
        public static extern Vector64<float> RoundToInt32TowardZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32TowardZero_f32")]
        public static extern float RoundToInt32TowardZero(float value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt32TowardZero_f64")]
        public static extern double RoundToInt32TowardZero(double value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64_v128f32")]
        public static extern Vector128<float> RoundToInt64(Vector128<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64_v128f64")]
        public static extern Vector128<double> RoundToInt64(Vector128<double> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64_v64f32")]
        public static extern Vector64<float> RoundToInt64(Vector64<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64_f32")]
        public static extern float RoundToInt64(float value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64_f64")]
        public static extern double RoundToInt64(double value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64TowardZero_v128f32")]
        public static extern Vector128<float> RoundToInt64TowardZero(Vector128<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64TowardZero_v128f64")]
        public static extern Vector128<double> RoundToInt64TowardZero(Vector128<double> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64TowardZero_v64f32")]
        public static extern Vector64<float> RoundToInt64TowardZero(Vector64<float> value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64TowardZero_f32")]
        public static extern float RoundToInt64TowardZero(float value);

        [CS2X.Native("cs2x_arm_Frintts_RoundToInt64TowardZero_f64")]
        public static extern double RoundToInt64TowardZero(double value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension frintts" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        [CS2X.NativeFeature("intrinsics-arm-frintts")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Frintts_Arm64_IsSupported")] get; }
        }
    }
}

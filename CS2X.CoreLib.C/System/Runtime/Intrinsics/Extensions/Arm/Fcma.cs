// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The arithmetic of complex numbers (FEAT_FCMA: FCADD and FCMLA). IsSupported is true in a build with "--simd-extension fcma" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
    [CS2X.NativeFeature("intrinsics-arm-fcma")]
    public abstract class Fcma : AdvSimd
    {
        internal Fcma() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Fcma_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Fcma_AddRotate90_v128f32_v128f32")]
        public static extern Vector128<float> AddRotate90(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Fcma_AddRotate270_v128f32_v128f32")]
        public static extern Vector128<float> AddRotate270(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAdd_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAdd(Vector128<float> addend, Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate90_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAddRotate90(Vector128<float> addend, Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate180_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAddRotate180(Vector128<float> addend, Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate270_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAddRotate270(Vector128<float> addend, Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_arm_Fcma_AddRotate90_v128f64_v128f64")]
        public static extern Vector128<double> AddRotate90(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Fcma_AddRotate270_v128f64_v128f64")]
        public static extern Vector128<double> AddRotate270(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAdd_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAdd(Vector128<double> addend, Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate90_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAddRotate90(Vector128<double> addend, Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate180_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAddRotate180(Vector128<double> addend, Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate270_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAddRotate270(Vector128<double> addend, Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_arm_Fcma_AddRotate90_v64f32_v64f32")]
        public static extern Vector64<float> AddRotate90(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_Fcma_AddRotate270_v64f32_v64f32")]
        public static extern Vector64<float> AddRotate270(Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAdd_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> MultiplyAdd(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate90_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> MultiplyAddRotate90(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate180_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> MultiplyAddRotate180(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate270_v64f32_v64f32_v64f32")]
        public static extern Vector64<float> MultiplyAddRotate270(Vector64<float> addend, Vector64<float> left, Vector64<float> right);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddBySelectedComplex_v128f32_v128f32_v128f32_u8")]
        public static extern Vector128<float> MultiplyAddBySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate90BySelectedComplex_v128f32_v128f32_v128f32_u8")]
        public static extern Vector128<float> MultiplyAddRotate90BySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate180BySelectedComplex_v128f32_v128f32_v128f32_u8")]
        public static extern Vector128<float> MultiplyAddRotate180BySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Fcma_MultiplyAddRotate270BySelectedComplex_v128f32_v128f32_v128f32_u8")]
        public static extern Vector128<float> MultiplyAddRotate270BySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension fcma" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        [CS2X.NativeFeature("intrinsics-arm-fcma")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Fcma_Arm64_IsSupported")] get; }
        }
    }
}

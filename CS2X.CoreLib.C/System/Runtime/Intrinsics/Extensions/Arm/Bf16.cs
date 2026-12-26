// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The BFloat16 instructions (FEAT_BF16). A BFloat16 number is its 16 bits in a ushort. IsSupported is true in a build with "--simd-extension bf16" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-bf16")]
    public abstract class Bf16 : AdvSimd
    {
        internal Bf16() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Bf16_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Bf16_DotProduct_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> DotProduct(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Bf16_DotProductBySelectedPair_v128f32_v128u16_v128u16_u8")]
        public static extern Vector128<float> DotProductBySelectedPair(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Bf16_MatrixMultiplyAdd_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> MatrixMultiplyAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Bf16_MultiplyWideningEvenAndAdd_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> MultiplyWideningEvenAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Bf16_MultiplyWideningOddAndAdd_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> MultiplyWideningOddAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Bf16_MultiplyWideningEvenBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8")]
        public static extern Vector128<float> MultiplyWideningEvenBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Bf16_MultiplyWideningOddBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8")]
        public static extern Vector128<float> MultiplyWideningOddBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToBFloat16_v128f32")]
        public static extern Vector64<ushort> ConvertToBFloat16(Vector128<float> value);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToBFloat16Lower_v128f32")]
        public static extern Vector128<ushort> ConvertToBFloat16Lower(Vector128<float> value);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToBFloat16Upper_v128u16_v128f32")]
        public static extern Vector128<ushort> ConvertToBFloat16Upper(Vector128<ushort> lower, Vector128<float> value);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToSingle_v64u16")]
        public static extern Vector128<float> ConvertToSingle(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToSingleLower_v128u16")]
        public static extern Vector128<float> ConvertToSingleLower(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToSingleUpper_v128u16")]
        public static extern Vector128<float> ConvertToSingleUpper(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToBFloat16_f32")]
        public static extern ushort ConvertToBFloat16(float value);

        [CS2X.Native("cs2x_arm_Bf16_ConvertToSingle_u16")]
        public static extern float ConvertToSingle(ushort value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension bf16" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-bf16")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Bf16_Arm64_IsSupported")] get; }
        }
    }
}

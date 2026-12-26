// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The widening products of half precision numbers that add to or subtract from floats (FEAT_FHM: FMLAL and FMLSL). IsSupported is true in a build with "--simd-extension fp16fml" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-fp16fml")]
    public abstract class Fp16Fml : ArmBase
    {
        internal Fp16Fml() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Fp16Fml_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningLowerAndAdd_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> MultiplyWideningLowerAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningLowerAndSubtract_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> MultiplyWideningLowerAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningUpperAndAdd_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> MultiplyWideningUpperAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningUpperAndSubtract_v128f32_v128u16_v128u16")]
        public static extern Vector128<float> MultiplyWideningUpperAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningLowerAndAdd_v64f32_v64u16_v64u16")]
        public static extern Vector64<float> MultiplyWideningLowerAndAdd(Vector64<float> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningLowerAndSubtract_v64f32_v64u16_v64u16")]
        public static extern Vector64<float> MultiplyWideningLowerAndSubtract(Vector64<float> minuend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningUpperAndAdd_v64f32_v64u16_v64u16")]
        public static extern Vector64<float> MultiplyWideningUpperAndAdd(Vector64<float> addend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningUpperAndSubtract_v64f32_v64u16_v64u16")]
        public static extern Vector64<float> MultiplyWideningUpperAndSubtract(Vector64<float> minuend, Vector64<ushort> left, Vector64<ushort> right);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningLowerBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8")]
        public static extern Vector128<float> MultiplyWideningLowerBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningLowerBySelectedScalarAndSubtract_v128f32_v128u16_v128u16_u8")]
        public static extern Vector128<float> MultiplyWideningLowerBySelectedScalarAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningUpperBySelectedScalarAndAdd_v128f32_v128u16_v128u16_u8")]
        public static extern Vector128<float> MultiplyWideningUpperBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Fp16Fml_MultiplyWideningUpperBySelectedScalarAndSubtract_v128f32_v128u16_v128u16_u8")]
        public static extern Vector128<float> MultiplyWideningUpperBySelectedScalarAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension fp16fml" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-fp16fml")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Fp16Fml_Arm64_IsSupported")] get; }
        }
    }
}

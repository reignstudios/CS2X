// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_sve_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The BFloat16 instructions of SVE. A BFloat16 number is its 16 bits in a ushort. IsSupported is true in a build with "--simd-extension sve" and "--simd-extension bf16" (which need "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-svebf16")]
    public abstract class SveBf16 : ArmBase
    {
        internal SveBf16() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveBf16_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_SveBf16_DotProduct_vtf32_vtu16_vtu16")]
        public static extern Vector<float> DotProduct(Vector<float> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_SveBf16_MatrixMultiplyAdd_vtf32_vtu16_vtu16")]
        public static extern Vector<float> MatrixMultiplyAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_SveBf16_MultiplyWideningEvenAndAdd_vtf32_vtu16_vtu16")]
        public static extern Vector<float> MultiplyWideningEvenAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_SveBf16_MultiplyWideningOddAndAdd_vtf32_vtu16_vtu16")]
        public static extern Vector<float> MultiplyWideningOddAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_SveBf16_ConvertToBFloat16Even_vtf32")]
        public static extern Vector<ushort> ConvertToBFloat16Even(Vector<float> value);

        [CS2X.Native("cs2x_arm_SveBf16_ConvertToBFloat16Odd_vtu16_vtf32")]
        public static extern Vector<ushort> ConvertToBFloat16Odd(Vector<ushort> even, Vector<float> value);

        [CS2X.Native("cs2x_arm_SveBf16_DotProductBySelectedPair128_vtf32_vtu16_vtu16_i32")]
        private static extern Vector<float> DotProductBySelectedPair128(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_SveBf16_MultiplyWideningEvenBySelectedScalarAndAdd128_vtf32_vtu16_vtu16_i32")]
        private static extern Vector<float> MultiplyWideningEvenBySelectedScalarAndAdd128(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_SveBf16_MultiplyWideningOddBySelectedScalarAndAdd128_vtf32_vtu16_vtu16_i32")]
        private static extern Vector<float> MultiplyWideningOddBySelectedScalarAndAdd128(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        public static Vector<float> DotProductBySelectedPair(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return DotProductBySelectedPair128(addend, left, right, rightIndex);
        }

        public static Vector<float> MultiplyWideningEvenBySelectedScalarAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyWideningEvenBySelectedScalarAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<float> MultiplyWideningOddBySelectedScalarAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyWideningOddBySelectedScalarAndAdd128(addend, left, right, rightIndex);
        }

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        [CS2X.NativeFeature("intrinsics-arm-svebf16")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveBf16_IsSupported")] get; }
        }
    }
}

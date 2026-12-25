// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The rounding doubling multiplications that add or subtract (SQRDMLAH and SQRDMLSH). IsSupported is true in a build with "--simd-extension rdm" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
    [CS2X.NativeFeature("intrinsics-arm-rdm")]
    public abstract class Rdm : AdvSimd
    {
        internal Rdm() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Rdm_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndAddSaturateHigh_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyRoundedDoublingAndAddSaturateHigh(Vector128<short> addend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndAddSaturateHigh_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> MultiplyRoundedDoublingAndAddSaturateHigh(Vector128<int> addend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndAddSaturateHigh_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyRoundedDoublingAndAddSaturateHigh(Vector64<short> addend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndAddSaturateHigh_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyRoundedDoublingAndAddSaturateHigh(Vector64<int> addend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndSubtractSaturateHigh_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector128<short> minuend, Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndSubtractSaturateHigh_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector128<int> minuend, Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndSubtractSaturateHigh_v64i16_v64i16_v64i16")]
        public static extern Vector64<short> MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector64<short> minuend, Vector64<short> left, Vector64<short> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingAndSubtractSaturateHigh_v64i32_v64i32_v64i32")]
        public static extern Vector64<int> MultiplyRoundedDoublingAndSubtractSaturateHigh(Vector64<int> minuend, Vector64<int> left, Vector64<int> right);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v128i16_v128i16_v128i16_u8")]
        public static extern Vector128<short> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<short> addend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v128i16_v128i16_v64i16_u8")]
        public static extern Vector128<short> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<short> addend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v128i32_v128i32_v128i32_u8")]
        public static extern Vector128<int> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<int> addend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v128i32_v128i32_v64i32_u8")]
        public static extern Vector128<int> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector128<int> addend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v64i16_v64i16_v128i16_u8")]
        public static extern Vector64<short> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<short> addend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v64i16_v64i16_v64i16_u8")]
        public static extern Vector64<short> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<short> addend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v64i32_v64i32_v128i32_u8")]
        public static extern Vector64<int> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<int> addend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh_v64i32_v64i32_v64i32_u8")]
        public static extern Vector64<int> MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh(Vector64<int> addend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v128i16_v128i16_v128i16_u8")]
        public static extern Vector128<short> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<short> minuend, Vector128<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v128i16_v128i16_v64i16_u8")]
        public static extern Vector128<short> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<short> minuend, Vector128<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v128i32_v128i32_v128i32_u8")]
        public static extern Vector128<int> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<int> minuend, Vector128<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v128i32_v128i32_v64i32_u8")]
        public static extern Vector128<int> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector128<int> minuend, Vector128<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v64i16_v64i16_v128i16_u8")]
        public static extern Vector64<short> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<short> minuend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v64i16_v64i16_v64i16_u8")]
        public static extern Vector64<short> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<short> minuend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v64i32_v64i32_v128i32_u8")]
        public static extern Vector64<int> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<int> minuend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

        [CS2X.Native("cs2x_arm_Rdm_MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh_v64i32_v64i32_v64i32_u8")]
        public static extern Vector64<int> MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh(Vector64<int> minuend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension rdm" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        [CS2X.NativeFeature("intrinsics-arm-rdm")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Rdm_Arm64_IsSupported")] get; }

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingAndAddSaturateHighScalar_v64i16_v64i16_v64i16")]
            public static extern Vector64<short> MultiplyRoundedDoublingAndAddSaturateHighScalar(Vector64<short> addend, Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingAndAddSaturateHighScalar_v64i32_v64i32_v64i32")]
            public static extern Vector64<int> MultiplyRoundedDoublingAndAddSaturateHighScalar(Vector64<int> addend, Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingAndSubtractSaturateHighScalar_v64i16_v64i16_v64i16")]
            public static extern Vector64<short> MultiplyRoundedDoublingAndSubtractSaturateHighScalar(Vector64<short> addend, Vector64<short> left, Vector64<short> right);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingAndSubtractSaturateHighScalar_v64i32_v64i32_v64i32")]
            public static extern Vector64<int> MultiplyRoundedDoublingAndSubtractSaturateHighScalar(Vector64<int> addend, Vector64<int> left, Vector64<int> right);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh_v64i16_v64i16_v128i16_u8")]
            public static extern Vector64<short> MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<short> addend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh_v64i16_v64i16_v64i16_u8")]
            public static extern Vector64<short> MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<short> addend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh_v64i32_v64i32_v128i32_u8")]
            public static extern Vector64<int> MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<int> addend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh_v64i32_v64i32_v64i32_u8")]
            public static extern Vector64<int> MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh(Vector64<int> addend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh_v64i16_v64i16_v128i16_u8")]
            public static extern Vector64<short> MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<short> minuend, Vector64<short> left, Vector128<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh_v64i16_v64i16_v64i16_u8")]
            public static extern Vector64<short> MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<short> minuend, Vector64<short> left, Vector64<short> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh_v64i32_v64i32_v128i32_u8")]
            public static extern Vector64<int> MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<int> minuend, Vector64<int> left, Vector128<int> right, [ConstantExpected] byte rightIndex);

            [CS2X.Native("cs2x_arm_Rdm_Arm64_MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh_v64i32_v64i32_v64i32_u8")]
            public static extern Vector64<int> MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh(Vector64<int> minuend, Vector64<int> left, Vector64<int> right, [ConstantExpected] byte rightIndex);
        }
    }
}

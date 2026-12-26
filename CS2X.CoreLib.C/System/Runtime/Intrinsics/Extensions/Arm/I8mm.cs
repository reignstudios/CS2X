// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The products of bytes of mixed signs and the matrix products of bytes (FEAT_I8MM: USDOT, SUDOT, SMMLA, UMMLA and USMMLA). IsSupported is true in a build with "--simd-extension i8mm" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-i8mm")]
    public abstract class I8mm : AdvSimd
    {
        internal I8mm() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_I8mm_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_I8mm_DotProduct_v128i32_v128u8_v128i8")]
        public static extern Vector128<int> DotProduct(Vector128<int> addend, Vector128<byte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_I8mm_DotProduct_v64i32_v64u8_v64i8")]
        public static extern Vector64<int> DotProduct(Vector64<int> addend, Vector64<byte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128u8_v128i8_u8")]
        public static extern Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<byte> left, Vector128<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128u8_v64i8_u8")]
        public static extern Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<byte> left, Vector64<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64u8_v128i8_u8")]
        public static extern Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<byte> left, Vector128<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64u8_v64i8_u8")]
        public static extern Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<byte> left, Vector64<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128i8_v128u8_u8")]
        public static extern Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<sbyte> left, Vector128<byte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v128i32_v128i8_v64u8_u8")]
        public static extern Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<sbyte> left, Vector64<byte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64i8_v128u8_u8")]
        public static extern Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<sbyte> left, Vector128<byte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_DotProductBySelectedQuadruplet_v64i32_v64i8_v64u8_u8")]
        public static extern Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<sbyte> left, Vector64<byte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_I8mm_MatrixMultiplyAdd_v128i32_v128i8_v128i8")]
        public static extern Vector128<int> MatrixMultiplyAdd(Vector128<int> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_I8mm_MatrixMultiplyAdd_v128u32_v128u8_v128u8")]
        public static extern Vector128<uint> MatrixMultiplyAdd(Vector128<uint> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_I8mm_MatrixMultiplyAdd_v128i32_v128u8_v128i8")]
        public static extern Vector128<int> MatrixMultiplyAdd(Vector128<int> addend, Vector128<byte> left, Vector128<sbyte> right);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension i8mm" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-i8mm")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_I8mm_Arm64_IsSupported")] get; }
        }
    }
}

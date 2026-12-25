// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The dot product of bytes (SDOT and UDOT). IsSupported is true in a build with "--simd-extension dp" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
    [CS2X.NativeFeature("intrinsics-arm-dp")]
    public abstract class Dp : AdvSimd
    {
        internal Dp() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Dp_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Dp_DotProduct_v128i32_v128i8_v128i8")]
        public static extern Vector128<int> DotProduct(Vector128<int> addend, Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_arm_Dp_DotProduct_v128u32_v128u8_v128u8")]
        public static extern Vector128<uint> DotProduct(Vector128<uint> addend, Vector128<byte> left, Vector128<byte> right);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v128i32_v128i8_v128i8_u8")]
        public static extern Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<sbyte> left, Vector128<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v128u32_v128u8_v128u8_u8")]
        public static extern Vector128<uint> DotProductBySelectedQuadruplet(Vector128<uint> addend, Vector128<byte> left, Vector128<byte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_Dp_DotProduct_v64i32_v64i8_v64i8")]
        public static extern Vector64<int> DotProduct(Vector64<int> addend, Vector64<sbyte> left, Vector64<sbyte> right);

        [CS2X.Native("cs2x_arm_Dp_DotProduct_v64u32_v64u8_v64u8")]
        public static extern Vector64<uint> DotProduct(Vector64<uint> addend, Vector64<byte> left, Vector64<byte> right);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v128i32_v128i8_v64i8_u8")]
        public static extern Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<sbyte> left, Vector64<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v128u32_v128u8_v64u8_u8")]
        public static extern Vector128<uint> DotProductBySelectedQuadruplet(Vector128<uint> addend, Vector128<byte> left, Vector64<byte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v64i32_v64i8_v128i8_u8")]
        public static extern Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<sbyte> left, Vector128<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v64i32_v64i8_v64i8_u8")]
        public static extern Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<sbyte> left, Vector64<sbyte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v64u32_v64u8_v128u8_u8")]
        public static extern Vector64<uint> DotProductBySelectedQuadruplet(Vector64<uint> addend, Vector64<byte> left, Vector128<byte> right, [ConstantExpected] byte rightScaledIndex);

        [CS2X.Native("cs2x_arm_Dp_DotProductBySelectedQuadruplet_v64u32_v64u8_v64u8_u8")]
        public static extern Vector64<uint> DotProductBySelectedQuadruplet(Vector64<uint> addend, Vector64<byte> left, Vector64<byte> right, [ConstantExpected] byte rightScaledIndex);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension dp" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        [CS2X.NativeFeature("intrinsics-arm-dp")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Dp_Arm64_IsSupported")] get; }
        }
    }
}

// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_sve_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The products of bytes of mixed signs and the matrix products of bytes of SVE. IsSupported is true in a build with "--simd-extension sve" and "--simd-extension i8mm" (which need "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-svei8mm")]
    public abstract class SveI8mm : ArmBase
    {
        internal SveI8mm() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveI8mm_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_SveI8mm_DotProduct_vti32_vtu8_vti8")]
        public static extern Vector<int> DotProduct(Vector<int> addend, Vector<byte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_SveI8mm_DotProduct_vti32_vti8_vtu8")]
        public static extern Vector<int> DotProduct(Vector<int> addend, Vector<sbyte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_SveI8mm_MatrixMultiplyAdd_vti32_vti8_vti8")]
        public static extern Vector<int> MatrixMultiplyAdd(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_SveI8mm_MatrixMultiplyAdd_vtu32_vtu8_vtu8")]
        public static extern Vector<uint> MatrixMultiplyAdd(Vector<uint> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_SveI8mm_MatrixMultiplyAdd_vti32_vtu8_vti8")]
        public static extern Vector<int> MatrixMultiplyAdd(Vector<int> addend, Vector<byte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_SveI8mm_DotProductBySelectedQuadruplet128_vti32_vtu8_vti8_i32")]
        private static extern Vector<int> DotProductBySelectedQuadruplet128(Vector<int> addend, Vector<byte> left, Vector<sbyte> right, int rightIndex);

        [CS2X.Native("cs2x_arm_SveI8mm_DotProductBySelectedQuadruplet128_vti32_vti8_vtu8_i32")]
        private static extern Vector<int> DotProductBySelectedQuadruplet128(Vector<int> addend, Vector<sbyte> left, Vector<byte> right, int rightIndex);

        public static Vector<int> DotProductBySelectedQuadruplet(Vector<int> addend, Vector<byte> left, Vector<sbyte> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return DotProductBySelectedQuadruplet128(addend, left, right, rightIndex);
        }

        public static Vector<int> DotProductBySelectedQuadruplet(Vector<int> addend, Vector<sbyte> left, Vector<byte> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return DotProductBySelectedQuadruplet128(addend, left, right, rightIndex);
        }

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        [CS2X.NativeFeature("intrinsics-arm-svei8mm")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SveI8mm_IsSupported")] get; }
        }
    }
}

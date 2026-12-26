// .NET has no class for these instructions (AGENTS.md, "Vectors and SIMD"). The functions are in
// Native/cs2x_intrinsics_arm_extensions.h.

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// The outer products of doubles of SME (FEAT_SME_F64F64): what the class Sme has for floats, for doubles.
    /// IsSupported is true in a build with "--simd-extension smef64f64", which brings "sme2".
    /// </summary>
    [CS2X.NativeFeature("intrinsics-arm-smef64f64")]
    public abstract class SmeF64f64 : Sme
    {
        internal SmeF64f64() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SmeF64f64_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_SmeF64f64_Multiply_f64")]
        private static extern void Multiply(double[] left, double[] right, double[] destination, int rows, int inner, int columns, int add);

        /// <summary>destination = left * right: left has rows * inner numbers, right inner * columns and destination rows * columns, each row by row.</summary>
        public static void MatrixMultiply(double[] left, double[] right, double[] destination, int rows, int inner, int columns)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckMatrices(left.Length, right.Length, destination.Length, rows, inner, columns);
            Multiply(left, right, destination, rows, inner, columns, 0);
        }

        /// <summary>destination = destination + left * right.</summary>
        public static void MatrixMultiplyAdd(double[] left, double[] right, double[] destination, int rows, int inner, int columns)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckMatrices(left.Length, right.Length, destination.Length, rows, inner, columns);
            Multiply(left, right, destination, rows, inner, columns, 1);
        }

        [CS2X.Native("cs2x_arm_SmeF64f64_Outer_f64")]
        private static extern void Outer(double[] left, int rows, double[] right, int columns, double[] destination, int subtract);

        /// <summary>destination[row, column] = destination[row, column] + left[row] * right[column].</summary>
        public static void AddOuterProduct(double[] left, double[] right, double[] destination)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckOuter(left.Length, right.Length, destination.Length);
            Outer(left, left.Length, right, right.Length, destination, 0);
        }

        /// <summary>destination[row, column] = destination[row, column] - left[row] * right[column].</summary>
        public static void SubtractOuterProduct(double[] left, double[] right, double[] destination)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckOuter(left.Length, right.Length, destination.Length);
            Outer(left, left.Length, right, right.Length, destination, 1);
        }
        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        [CS2X.NativeFeature("intrinsics-arm-smef64f64")]
        public new abstract class Arm64 : Sme.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_SmeF64f64_IsSupported")] get; }
        }
    }
}

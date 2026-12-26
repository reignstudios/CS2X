// .NET has no class for these instructions (AGENTS.md, "Vectors and SIMD"). The functions are in
// Native/cs2x_intrinsics_arm_extensions.h.

using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// SME2, the Scalable Matrix Extension. Its instructions run in the streaming mode of the processor, which
    /// has registers of its own width and, on the processors of Apple, none of the NEON instructions the rest
    /// of a program is made of. So no method here is one instruction: each is a whole operation over arrays,
    /// which enters the mode, works and leaves it. A result does not depend on the width of the registers
    /// (DOCS.md, "The intrinsics classes"). IsSupported is true in a build with "--simd-extension sme2" (which needs "--simd-level
    /// armv8-a"), which is for Clang and GCC on macOS and Linux and not for a build with SVE.
    /// </summary>
    [CS2X.NativeFeature("intrinsics-arm-sme")]
    public abstract class Sme : ArmBase
    {
        internal Sme() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sme_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sme_VectorBits")]
        private static extern int VectorBits();

        /// <summary>The width of the registers in streaming mode, in bits.</summary>
        public static int StreamingVectorBits { get { return VectorBits(); } }

        internal static void CheckMatrices(int left, int right, int destination, int rows, int inner, int columns)
        {
            if (rows < 0) throw new ArgumentOutOfRangeException("rows");
            if (inner < 0) throw new ArgumentOutOfRangeException("inner");
            if (columns < 0) throw new ArgumentOutOfRangeException("columns");
            if (left < (long)rows * inner) throw new ArgumentException("The array 'left' is shorter than rows * inner.");
            if (right < (long)inner * columns) throw new ArgumentException("The array 'right' is shorter than inner * columns.");
            if (destination < (long)rows * columns) throw new ArgumentException("The array 'destination' is shorter than rows * columns.");
        }

        internal static void CheckOuter(int left, int right, int destination)
        {
            if (destination < (long)left * right) throw new ArgumentException("The array 'destination' is shorter than left.Length * right.Length.");
        }

        private static void CheckSameLength(int left, int right)
        {
            if (left != right) throw new ArgumentException("The arrays 'left' and 'right' do not have the same length.");
        }

        [CS2X.Native("cs2x_arm_Sme_Multiply_f32")]
        private static extern void Multiply(float[] left, float[] right, float[] destination, int rows, int inner, int columns, int add);

        /// <summary>destination = left * right: left has rows * inner numbers, right inner * columns and destination rows * columns, each row by row.</summary>
        public static void MatrixMultiply(float[] left, float[] right, float[] destination, int rows, int inner, int columns)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckMatrices(left.Length, right.Length, destination.Length, rows, inner, columns);
            Multiply(left, right, destination, rows, inner, columns, 0);
        }

        /// <summary>destination = destination + left * right.</summary>
        public static void MatrixMultiplyAdd(float[] left, float[] right, float[] destination, int rows, int inner, int columns)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckMatrices(left.Length, right.Length, destination.Length, rows, inner, columns);
            Multiply(left, right, destination, rows, inner, columns, 1);
        }

        [CS2X.Native("cs2x_arm_Sme_Outer_f32")]
        private static extern void Outer(float[] left, int rows, float[] right, int columns, float[] destination, int subtract);

        /// <summary>destination[row, column] = destination[row, column] + left[row] * right[column].</summary>
        public static void AddOuterProduct(float[] left, float[] right, float[] destination)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckOuter(left.Length, right.Length, destination.Length);
            Outer(left, left.Length, right, right.Length, destination, 0);
        }

        /// <summary>destination[row, column] = destination[row, column] - left[row] * right[column].</summary>
        public static void SubtractOuterProduct(float[] left, float[] right, float[] destination)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            if (destination == null) throw new ArgumentNullException("destination");
            CheckOuter(left.Length, right.Length, destination.Length);
            Outer(left, left.Length, right, right.Length, destination, 1);
        }

        [CS2X.Native("cs2x_arm_Sme_Dot_f32")]
        private static extern float Dot(float[] left, float[] right, long length);

        /// <summary>The sum of the products left[i] * right[i] (DOCS.md says in which order).</summary>
        public static float DotProduct(float[] left, float[] right)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            CheckSameLength(left.Length, right.Length);
            return Dot(left, right, left.Length);
        }

        [CS2X.Native("cs2x_arm_Sme_Dot_f64")]
        private static extern double Dot(double[] left, double[] right, long length);

        /// <summary>The sum of the products left[i] * right[i] (DOCS.md says in which order).</summary>
        public static double DotProduct(double[] left, double[] right)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            CheckSameLength(left.Length, right.Length);
            return Dot(left, right, left.Length);
        }

        [CS2X.Native("cs2x_arm_Sme_Dot_s8")]
        private static extern long Dot(sbyte[] left, sbyte[] right, long length);

        /// <summary>The sum of the products left[i] * right[i].</summary>
        public static long DotProduct(sbyte[] left, sbyte[] right)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            CheckSameLength(left.Length, right.Length);
            return Dot(left, right, left.Length);
        }

        [CS2X.Native("cs2x_arm_Sme_Dot_u8")]
        private static extern ulong Dot(byte[] left, byte[] right, long length);

        /// <summary>The sum of the products left[i] * right[i].</summary>
        public static ulong DotProduct(byte[] left, byte[] right)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            CheckSameLength(left.Length, right.Length);
            return Dot(left, right, left.Length);
        }

        [CS2X.Native("cs2x_arm_Sme_Dot_s16")]
        private static extern long Dot(short[] left, short[] right, long length);

        /// <summary>The sum of the products left[i] * right[i].</summary>
        public static long DotProduct(short[] left, short[] right)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            CheckSameLength(left.Length, right.Length);
            return Dot(left, right, left.Length);
        }

        [CS2X.Native("cs2x_arm_Sme_Dot_u16")]
        private static extern ulong Dot(ushort[] left, ushort[] right, long length);

        /// <summary>The sum of the products left[i] * right[i].</summary>
        public static ulong DotProduct(ushort[] left, ushort[] right)
        {
            if (left == null) throw new ArgumentNullException("left");
            if (right == null) throw new ArgumentNullException("right");
            CheckSameLength(left.Length, right.Length);
            return Dot(left, right, left.Length);
        }

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        [CS2X.NativeFeature("intrinsics-arm-sme")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sme_IsSupported")] get; }
        }
    }
}

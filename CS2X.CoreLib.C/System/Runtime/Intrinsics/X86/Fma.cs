// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>FMA. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-fma")]
    public abstract class Fma : Avx
    {
        internal Fma() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Fma_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Fma_MultiplyAdd_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAdd(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAdd_v256f32_v256f32_v256f32")]
        public static extern Vector256<float> MultiplyAdd(Vector256<float> a, Vector256<float> b, Vector256<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAdd_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAdd(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAdd_v256f64_v256f64_v256f64")]
        public static extern Vector256<double> MultiplyAdd(Vector256<double> a, Vector256<double> b, Vector256<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddScalar_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAddScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddScalar_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAddScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtract_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplySubtract(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtract_v256f32_v256f32_v256f32")]
        public static extern Vector256<float> MultiplySubtract(Vector256<float> a, Vector256<float> b, Vector256<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtract_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplySubtract(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtract_v256f64_v256f64_v256f64")]
        public static extern Vector256<double> MultiplySubtract(Vector256<double> a, Vector256<double> b, Vector256<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractScalar_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplySubtractScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractScalar_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplySubtractScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddNegated_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAddNegated(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddNegated_v256f32_v256f32_v256f32")]
        public static extern Vector256<float> MultiplyAddNegated(Vector256<float> a, Vector256<float> b, Vector256<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddNegated_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAddNegated(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddNegated_v256f64_v256f64_v256f64")]
        public static extern Vector256<double> MultiplyAddNegated(Vector256<double> a, Vector256<double> b, Vector256<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddNegatedScalar_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAddNegatedScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddNegatedScalar_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAddNegatedScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractNegated_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplySubtractNegated(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractNegated_v256f32_v256f32_v256f32")]
        public static extern Vector256<float> MultiplySubtractNegated(Vector256<float> a, Vector256<float> b, Vector256<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractNegated_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplySubtractNegated(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractNegated_v256f64_v256f64_v256f64")]
        public static extern Vector256<double> MultiplySubtractNegated(Vector256<double> a, Vector256<double> b, Vector256<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractNegatedScalar_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplySubtractNegatedScalar(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractNegatedScalar_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplySubtractNegatedScalar(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddSubtract_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplyAddSubtract(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddSubtract_v256f32_v256f32_v256f32")]
        public static extern Vector256<float> MultiplyAddSubtract(Vector256<float> a, Vector256<float> b, Vector256<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddSubtract_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplyAddSubtract(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplyAddSubtract_v256f64_v256f64_v256f64")]
        public static extern Vector256<double> MultiplyAddSubtract(Vector256<double> a, Vector256<double> b, Vector256<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractAdd_v128f32_v128f32_v128f32")]
        public static extern Vector128<float> MultiplySubtractAdd(Vector128<float> a, Vector128<float> b, Vector128<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractAdd_v256f32_v256f32_v256f32")]
        public static extern Vector256<float> MultiplySubtractAdd(Vector256<float> a, Vector256<float> b, Vector256<float> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractAdd_v128f64_v128f64_v128f64")]
        public static extern Vector128<double> MultiplySubtractAdd(Vector128<double> a, Vector128<double> b, Vector128<double> c);

        [CS2X.Native("cs2x_x86_Fma_MultiplySubtractAdd_v256f64_v256f64_v256f64")]
        public static extern Vector256<double> MultiplySubtractAdd(Vector256<double> a, Vector256<double> b, Vector256<double> c);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-fma")]
        public new abstract class X64 : Avx.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Fma_X64_IsSupported")] get; }
        }
    }
}

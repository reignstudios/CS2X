// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>SSE3. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-sse3")]
    public abstract class Sse3 : Sse2
    {
        internal Sse3() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse3_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Sse3_AddSubtract_v128f32_v128f32")]
        public static extern Vector128<float> AddSubtract(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse3_AddSubtract_v128f64_v128f64")]
        public static extern Vector128<double> AddSubtract(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse3_HorizontalAdd_v128f32_v128f32")]
        public static extern Vector128<float> HorizontalAdd(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse3_HorizontalAdd_v128f64_v128f64")]
        public static extern Vector128<double> HorizontalAdd(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse3_HorizontalSubtract_v128f32_v128f32")]
        public static extern Vector128<float> HorizontalSubtract(Vector128<float> left, Vector128<float> right);

        [CS2X.Native("cs2x_x86_Sse3_HorizontalSubtract_v128f64_v128f64")]
        public static extern Vector128<double> HorizontalSubtract(Vector128<double> left, Vector128<double> right);

        [CS2X.Native("cs2x_x86_Sse3_MoveAndDuplicate_v128f64")]
        public static extern Vector128<double> MoveAndDuplicate(Vector128<double> value);

        [CS2X.Native("cs2x_x86_Sse3_MoveHighAndDuplicate_v128f32")]
        public static extern Vector128<float> MoveHighAndDuplicate(Vector128<float> value);

        [CS2X.Native("cs2x_x86_Sse3_MoveLowAndDuplicate_v128f32")]
        public static extern Vector128<float> MoveLowAndDuplicate(Vector128<float> value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-sse3")]
        public new abstract class X64 : Sse2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Sse3_X64_IsSupported")] get; }
        }
    }
}

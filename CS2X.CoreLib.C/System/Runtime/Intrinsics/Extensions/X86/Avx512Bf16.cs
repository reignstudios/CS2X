// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>AVX-512 BF16. IsSupported is true in a build with "--simd-extension avx512bf16" (which needs "--simd-level x86-64-v4").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512bf16")]
    public abstract class Avx512Bf16 : Avx512BW
    {
        internal Avx512Bf16() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Bf16_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512Bf16_ConvertToBFloat16_v512f32")]
        public static extern Vector256<ushort> ConvertToBFloat16(Vector512<float> value);

        [CS2X.Native("cs2x_x86_Avx512Bf16_ConvertToBFloat16_v512f32_v512f32")]
        public static extern Vector512<ushort> ConvertToBFloat16(Vector512<float> lower, Vector512<float> upper);

        [CS2X.Native("cs2x_x86_Avx512Bf16_DotProduct_v512f32_v512u16_v512u16")]
        public static extern Vector512<float> DotProduct(Vector512<float> addend, Vector512<ushort> left, Vector512<ushort> right);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512bf16" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512bf16")]
        public new abstract class VL : Avx512BW.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Bf16_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v128f32")]
            public static extern Vector128<ushort> ConvertToBFloat16(Vector128<float> value);

            [CS2X.Native("cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v128f32_v128f32")]
            public static extern Vector128<ushort> ConvertToBFloat16(Vector128<float> lower, Vector128<float> upper);

            [CS2X.Native("cs2x_x86_Avx512Bf16_VL_DotProduct_v128f32_v128u16_v128u16")]
            public static extern Vector128<float> DotProduct(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v256f32")]
            public static extern Vector128<ushort> ConvertToBFloat16(Vector256<float> value);

            [CS2X.Native("cs2x_x86_Avx512Bf16_VL_ConvertToBFloat16_v256f32_v256f32")]
            public static extern Vector256<ushort> ConvertToBFloat16(Vector256<float> lower, Vector256<float> upper);

            [CS2X.Native("cs2x_x86_Avx512Bf16_VL_DotProduct_v256f32_v256u16_v256u16")]
            public static extern Vector256<float> DotProduct(Vector256<float> addend, Vector256<ushort> left, Vector256<ushort> right);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512bf16" (which needs "--simd-level x86-64-v4").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512bf16")]
        public new abstract class X64 : Avx512BW.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512Bf16_X64_IsSupported")] get; }
        }
    }
}

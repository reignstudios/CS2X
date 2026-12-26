// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>AVX-NE-CONVERT. IsSupported is true in a build with "--simd-extension avxneconvert" (which needs "--simd-level x86-64-v3").</summary>
    [CS2X.NativeFeature("intrinsics-x86-avxneconvert")]
    public abstract class AvxNeConvert : Avx2
    {
        internal AvxNeConvert() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxNeConvert_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_AvxNeConvert_BroadcastBFloat16ToVector128Single_u16")]
        public static extern Vector128<float> BroadcastBFloat16ToVector128Single(ushort value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_BroadcastHalfToVector128Single_u16")]
        public static extern Vector128<float> BroadcastHalfToVector128Single(ushort value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertEvenBFloat16ToVector128Single_v128u16")]
        public static extern Vector128<float> ConvertEvenBFloat16ToVector128Single(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertOddBFloat16ToVector128Single_v128u16")]
        public static extern Vector128<float> ConvertOddBFloat16ToVector128Single(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertEvenHalfToVector128Single_v128u16")]
        public static extern Vector128<float> ConvertEvenHalfToVector128Single(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertOddHalfToVector128Single_v128u16")]
        public static extern Vector128<float> ConvertOddHalfToVector128Single(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertToBFloat16_v128f32")]
        public static extern Vector128<ushort> ConvertToBFloat16(Vector128<float> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_BroadcastBFloat16ToVector256Single_u16")]
        public static extern Vector256<float> BroadcastBFloat16ToVector256Single(ushort value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_BroadcastHalfToVector256Single_u16")]
        public static extern Vector256<float> BroadcastHalfToVector256Single(ushort value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertEvenBFloat16ToVector256Single_v256u16")]
        public static extern Vector256<float> ConvertEvenBFloat16ToVector256Single(Vector256<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertOddBFloat16ToVector256Single_v256u16")]
        public static extern Vector256<float> ConvertOddBFloat16ToVector256Single(Vector256<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertEvenHalfToVector256Single_v256u16")]
        public static extern Vector256<float> ConvertEvenHalfToVector256Single(Vector256<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertOddHalfToVector256Single_v256u16")]
        public static extern Vector256<float> ConvertOddHalfToVector256Single(Vector256<ushort> value);

        [CS2X.Native("cs2x_x86_AvxNeConvert_ConvertToBFloat16_v256f32")]
        public static extern Vector128<ushort> ConvertToBFloat16(Vector256<float> value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avxneconvert" (which needs "--simd-level x86-64-v3").</summary>
        [CS2X.NativeFeature("intrinsics-x86-avxneconvert")]
        public new abstract class X64 : Avx2.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_AvxNeConvert_X64_IsSupported")] get; }
        }
    }
}

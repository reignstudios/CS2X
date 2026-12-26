// Written by a generator (it is not in the repository). The class is one of the instruction sets .NET has no
// class for: IL2X has it under the same name with the same methods, and each method is the function of the C
// compiler it names in Native/cs2x_intrinsics_x86_extensions.h. A change is made in the generator's output
// by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>F16C: half precision numbers to and from floats. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-f16c")]
    public abstract class F16c : Avx
    {
        internal F16c() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_F16c_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_F16c_ConvertToVector128Single_v128u16")]
        public static extern Vector128<float> ConvertToVector128Single(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_F16c_ConvertToVector256Single_v128u16")]
        public static extern Vector256<float> ConvertToVector256Single(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_F16c_ConvertToVector128Half_v128f32_u8")]
        public static extern Vector128<ushort> ConvertToVector128Half(Vector128<float> value, [ConstantExpected] byte mode);

        [CS2X.Native("cs2x_x86_F16c_ConvertToVector128Half_v256f32_u8")]
        public static extern Vector128<ushort> ConvertToVector128Half(Vector256<float> value, [ConstantExpected] byte mode);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v3" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-f16c")]
        public new abstract class X64 : Avx.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_F16c_X64_IsSupported")] get; }
        }
    }
}

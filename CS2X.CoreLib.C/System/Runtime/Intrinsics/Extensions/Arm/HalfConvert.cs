// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The conversions between half precision numbers (16 bits) and floats (FCVTL and FCVTN), which every ARM64 processor has. A half precision number is its 16 bits in a ushort. IsSupported is true in a build with "--simd-level armv8-a" and up.</summary>
    [CS2X.NativeFeature("intrinsics-arm-halfconvert")]
    public abstract class HalfConvert : ArmBase
    {
        internal HalfConvert() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_HalfConvert_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_HalfConvert_ConvertToSingle_v64u16")]
        public static extern Vector128<float> ConvertToSingle(Vector64<ushort> value);

        [CS2X.Native("cs2x_arm_HalfConvert_ConvertToSingleUpper_v128u16")]
        public static extern Vector128<float> ConvertToSingleUpper(Vector128<ushort> value);

        [CS2X.Native("cs2x_arm_HalfConvert_ConvertToHalf_v128f32")]
        public static extern Vector64<ushort> ConvertToHalf(Vector128<float> value);

        [CS2X.Native("cs2x_arm_HalfConvert_ConvertToHalfUpper_v64u16_v128f32")]
        public static extern Vector128<ushort> ConvertToHalfUpper(Vector64<ushort> lower, Vector128<float> value);

        [CS2X.Native("cs2x_arm_HalfConvert_ConvertToSingle_u16")]
        public static extern float ConvertToSingle(ushort value);

        [CS2X.Native("cs2x_arm_HalfConvert_ConvertToHalf_f32")]
        public static extern ushort ConvertToHalf(float value);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level armv8-a" and up.</summary>
        [CS2X.NativeFeature("intrinsics-arm-halfconvert")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_HalfConvert_Arm64_IsSupported")] get; }
        }
    }
}

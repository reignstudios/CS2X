// Written by a generator (it is not in the repository): .NET has no class for these instructions, and each
// method is the function of the C compiler it names in Native/cs2x_intrinsics_arm_extensions.h. A change is
// made in the generator's output by hand, here and in the header, or by writing such a generator again
// (AGENTS.md, "Vectors and SIMD").

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.Arm;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>The lookups with indices of 2 and 4 bits (FEAT_LUT: LUTI2 and LUTI4). IsSupported is true in a build with "--simd-extension lut" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-lut")]
    public abstract class Lut : AdvSimd
    {
        internal Lut() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Lut_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Lut_Lookup2Bit_v128u8_v128u8_u8")]
        public static extern Vector128<byte> Lookup2Bit(Vector128<byte> table, Vector128<byte> indices, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Lut_Lookup2Bit_v128i8_v128u8_u8")]
        public static extern Vector128<sbyte> Lookup2Bit(Vector128<sbyte> table, Vector128<byte> indices, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Lut_Lookup2Bit_v128u16_v128u8_u8")]
        public static extern Vector128<ushort> Lookup2Bit(Vector128<ushort> table, Vector128<byte> indices, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Lut_Lookup2Bit_v128i16_v128u8_u8")]
        public static extern Vector128<short> Lookup2Bit(Vector128<short> table, Vector128<byte> indices, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Lut_Lookup4Bit_v128u8_v128u8_u8")]
        public static extern Vector128<byte> Lookup4Bit(Vector128<byte> table, Vector128<byte> indices, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Lut_Lookup4Bit_v128i8_v128u8_u8")]
        public static extern Vector128<sbyte> Lookup4Bit(Vector128<sbyte> table, Vector128<byte> indices, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Lut_Lookup4Bit_v128u16_v128u16_v128u8_u8")]
        public static extern Vector128<ushort> Lookup4Bit(Vector128<ushort> table0, Vector128<ushort> table1, Vector128<byte> indices, [ConstantExpected] byte index);

        [CS2X.Native("cs2x_arm_Lut_Lookup4Bit_v128i16_v128i16_v128u8_u8")]
        public static extern Vector128<short> Lookup4Bit(Vector128<short> table0, Vector128<short> table1, Vector128<byte> indices, [ConstantExpected] byte index);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension lut" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-lut")]
        public new abstract class Arm64 : AdvSimd.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Lut_Arm64_IsSupported")] get; }
        }
    }
}

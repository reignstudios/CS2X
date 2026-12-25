// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_arm.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The SHA-3 instructions (EOR3, RAX1, XAR and BCAX). IsSupported is true in a build with "--simd-extension sha3" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sha3")]
    public abstract class Sha3 : ArmBase
    {
        internal Sha3() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha3_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128u8_v128u8_v128u8")]
        public static extern Vector128<byte> BitwiseClearXor(Vector128<byte> xor, Vector128<byte> value, Vector128<byte> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> BitwiseClearXor(Vector128<short> xor, Vector128<short> value, Vector128<short> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> BitwiseClearXor(Vector128<int> xor, Vector128<int> value, Vector128<int> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128i64_v128i64_v128i64")]
        public static extern Vector128<long> BitwiseClearXor(Vector128<long> xor, Vector128<long> value, Vector128<long> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128i8_v128i8_v128i8")]
        public static extern Vector128<sbyte> BitwiseClearXor(Vector128<sbyte> xor, Vector128<sbyte> value, Vector128<sbyte> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> BitwiseClearXor(Vector128<ushort> xor, Vector128<ushort> value, Vector128<ushort> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> BitwiseClearXor(Vector128<uint> xor, Vector128<uint> value, Vector128<uint> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseClearXor_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> BitwiseClearXor(Vector128<ulong> xor, Vector128<ulong> value, Vector128<ulong> mask);

        [CS2X.Native("cs2x_arm_Sha3_BitwiseRotateLeftBy1AndXor_v128u64_v128u64")]
        public static extern Vector128<ulong> BitwiseRotateLeftBy1AndXor(Vector128<ulong> xor, Vector128<ulong> rol1);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128u8_v128u8_v128u8")]
        public static extern Vector128<byte> Xor(Vector128<byte> value1, Vector128<byte> value2, Vector128<byte> value3);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128i16_v128i16_v128i16")]
        public static extern Vector128<short> Xor(Vector128<short> value1, Vector128<short> value2, Vector128<short> value3);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128i32_v128i32_v128i32")]
        public static extern Vector128<int> Xor(Vector128<int> value1, Vector128<int> value2, Vector128<int> value3);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128i64_v128i64_v128i64")]
        public static extern Vector128<long> Xor(Vector128<long> value1, Vector128<long> value2, Vector128<long> value3);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128i8_v128i8_v128i8")]
        public static extern Vector128<sbyte> Xor(Vector128<sbyte> value1, Vector128<sbyte> value2, Vector128<sbyte> value3);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128u16_v128u16_v128u16")]
        public static extern Vector128<ushort> Xor(Vector128<ushort> value1, Vector128<ushort> value2, Vector128<ushort> value3);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128u32_v128u32_v128u32")]
        public static extern Vector128<uint> Xor(Vector128<uint> value1, Vector128<uint> value2, Vector128<uint> value3);

        [CS2X.Native("cs2x_arm_Sha3_Xor_v128u64_v128u64_v128u64")]
        public static extern Vector128<ulong> Xor(Vector128<ulong> value1, Vector128<ulong> value2, Vector128<ulong> value3);

        [CS2X.Native("cs2x_arm_Sha3_XorRotateRight_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> XorRotateRight(Vector128<ulong> left, Vector128<ulong> right, [ConstantExpected] byte count);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha3" (which needs "--simd-level armv8-a").</summary>
        [CS2X.NativeFeature("intrinsics-arm-sha3")]
        public new abstract class Arm64 : ArmBase.Arm64
        {
            internal Arm64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sha3_Arm64_IsSupported")] get; }
        }
    }
}

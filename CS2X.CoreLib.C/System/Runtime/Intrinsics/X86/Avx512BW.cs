// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>AVX-512 BW. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-avx512bw")]
    public abstract class Avx512BW : Avx512F
    {
        internal Avx512BW() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512BW_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Avx512BW_Abs_v512i8")]
        public static extern Vector512<byte> Abs(Vector512<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_Abs_v512i16")]
        public static extern Vector512<ushort> Abs(Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512BW_Add_v512i8_v512i8")]
        public static extern Vector512<sbyte> Add(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Add_v512u8_v512u8")]
        public static extern Vector512<byte> Add(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Add_v512i16_v512i16")]
        public static extern Vector512<short> Add(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Add_v512u16_v512u16")]
        public static extern Vector512<ushort> Add(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Subtract_v512i8_v512i8")]
        public static extern Vector512<sbyte> Subtract(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Subtract_v512u8_v512u8")]
        public static extern Vector512<byte> Subtract(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Subtract_v512i16_v512i16")]
        public static extern Vector512<short> Subtract(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Subtract_v512u16_v512u16")]
        public static extern Vector512<ushort> Subtract(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_AddSaturate_v512i8_v512i8")]
        public static extern Vector512<sbyte> AddSaturate(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_AddSaturate_v512u8_v512u8")]
        public static extern Vector512<byte> AddSaturate(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_AddSaturate_v512i16_v512i16")]
        public static extern Vector512<short> AddSaturate(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_AddSaturate_v512u16_v512u16")]
        public static extern Vector512<ushort> AddSaturate(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_SubtractSaturate_v512i8_v512i8")]
        public static extern Vector512<sbyte> SubtractSaturate(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_SubtractSaturate_v512u8_v512u8")]
        public static extern Vector512<byte> SubtractSaturate(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_SubtractSaturate_v512i16_v512i16")]
        public static extern Vector512<short> SubtractSaturate(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_SubtractSaturate_v512u16_v512u16")]
        public static extern Vector512<ushort> SubtractSaturate(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Max_v512i8_v512i8")]
        public static extern Vector512<sbyte> Max(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Max_v512u8_v512u8")]
        public static extern Vector512<byte> Max(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Max_v512i16_v512i16")]
        public static extern Vector512<short> Max(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Max_v512u16_v512u16")]
        public static extern Vector512<ushort> Max(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Min_v512i8_v512i8")]
        public static extern Vector512<sbyte> Min(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Min_v512u8_v512u8")]
        public static extern Vector512<byte> Min(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Min_v512i16_v512i16")]
        public static extern Vector512<short> Min(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Min_v512u16_v512u16")]
        public static extern Vector512<ushort> Min(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Average_v512u8_v512u8")]
        public static extern Vector512<byte> Average(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_Average_v512u16_v512u16")]
        public static extern Vector512<ushort> Average(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_MultiplyHigh_v512i16_v512i16")]
        public static extern Vector512<short> MultiplyHigh(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_MultiplyHigh_v512u16_v512u16")]
        public static extern Vector512<ushort> MultiplyHigh(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_MultiplyHighRoundScale_v512i16_v512i16")]
        public static extern Vector512<short> MultiplyHighRoundScale(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_MultiplyLow_v512i16_v512i16")]
        public static extern Vector512<short> MultiplyLow(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_MultiplyLow_v512u16_v512u16")]
        public static extern Vector512<ushort> MultiplyLow(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_MultiplyAddAdjacent_v512i16_v512i16")]
        public static extern Vector512<int> MultiplyAddAdjacent(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_MultiplyAddAdjacent_v512u8_v512i8")]
        public static extern Vector512<short> MultiplyAddAdjacent(Vector512<byte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_PackSignedSaturate_v512i16_v512i16")]
        public static extern Vector512<sbyte> PackSignedSaturate(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_PackSignedSaturate_v512i32_v512i32")]
        public static extern Vector512<short> PackSignedSaturate(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512BW_PackUnsignedSaturate_v512i16_v512i16")]
        public static extern Vector512<byte> PackUnsignedSaturate(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_PackUnsignedSaturate_v512i32_v512i32")]
        public static extern Vector512<ushort> PackUnsignedSaturate(Vector512<int> left, Vector512<int> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareEqual_v512i8_v512i8")]
        public static extern Vector512<sbyte> CompareEqual(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareEqual_v512u8_v512u8")]
        public static extern Vector512<byte> CompareEqual(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareEqual_v512i16_v512i16")]
        public static extern Vector512<short> CompareEqual(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareEqual_v512u16_v512u16")]
        public static extern Vector512<ushort> CompareEqual(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThan_v512i8_v512i8")]
        public static extern Vector512<sbyte> CompareGreaterThan(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThan_v512u8_v512u8")]
        public static extern Vector512<byte> CompareGreaterThan(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThan_v512i16_v512i16")]
        public static extern Vector512<short> CompareGreaterThan(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThan_v512u16_v512u16")]
        public static extern Vector512<ushort> CompareGreaterThan(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThanOrEqual_v512i8_v512i8")]
        public static extern Vector512<sbyte> CompareGreaterThanOrEqual(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThanOrEqual_v512u8_v512u8")]
        public static extern Vector512<byte> CompareGreaterThanOrEqual(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThanOrEqual_v512i16_v512i16")]
        public static extern Vector512<short> CompareGreaterThanOrEqual(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareGreaterThanOrEqual_v512u16_v512u16")]
        public static extern Vector512<ushort> CompareGreaterThanOrEqual(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThan_v512i8_v512i8")]
        public static extern Vector512<sbyte> CompareLessThan(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThan_v512u8_v512u8")]
        public static extern Vector512<byte> CompareLessThan(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThan_v512i16_v512i16")]
        public static extern Vector512<short> CompareLessThan(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThan_v512u16_v512u16")]
        public static extern Vector512<ushort> CompareLessThan(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThanOrEqual_v512i8_v512i8")]
        public static extern Vector512<sbyte> CompareLessThanOrEqual(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThanOrEqual_v512u8_v512u8")]
        public static extern Vector512<byte> CompareLessThanOrEqual(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThanOrEqual_v512i16_v512i16")]
        public static extern Vector512<short> CompareLessThanOrEqual(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareLessThanOrEqual_v512u16_v512u16")]
        public static extern Vector512<ushort> CompareLessThanOrEqual(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareNotEqual_v512i8_v512i8")]
        public static extern Vector512<sbyte> CompareNotEqual(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareNotEqual_v512u8_v512u8")]
        public static extern Vector512<byte> CompareNotEqual(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareNotEqual_v512i16_v512i16")]
        public static extern Vector512<short> CompareNotEqual(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_CompareNotEqual_v512u16_v512u16")]
        public static extern Vector512<ushort> CompareNotEqual(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_BlendVariable_v512i8_v512i8_v512i8")]
        public static extern Vector512<sbyte> BlendVariable(Vector512<sbyte> left, Vector512<sbyte> right, Vector512<sbyte> mask);

        [CS2X.Native("cs2x_x86_Avx512BW_BlendVariable_v512u8_v512u8_v512u8")]
        public static extern Vector512<byte> BlendVariable(Vector512<byte> left, Vector512<byte> right, Vector512<byte> mask);

        [CS2X.Native("cs2x_x86_Avx512BW_BlendVariable_v512i16_v512i16_v512i16")]
        public static extern Vector512<short> BlendVariable(Vector512<short> left, Vector512<short> right, Vector512<short> mask);

        [CS2X.Native("cs2x_x86_Avx512BW_BlendVariable_v512u16_v512u16_v512u16")]
        public static extern Vector512<ushort> BlendVariable(Vector512<ushort> left, Vector512<ushort> right, Vector512<ushort> mask);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogical_v512i16_u8")]
        public static extern Vector512<short> ShiftLeftLogical(Vector512<short> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogical_v512i16_v128i16")]
        public static extern Vector512<short> ShiftLeftLogical(Vector512<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogicalVariable_v512i16_v512u16")]
        public static extern Vector512<short> ShiftLeftLogicalVariable(Vector512<short> value, Vector512<ushort> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogical_v512u16_u8")]
        public static extern Vector512<ushort> ShiftLeftLogical(Vector512<ushort> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogical_v512u16_v128u16")]
        public static extern Vector512<ushort> ShiftLeftLogical(Vector512<ushort> value, Vector128<ushort> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogicalVariable_v512u16_v512u16")]
        public static extern Vector512<ushort> ShiftLeftLogicalVariable(Vector512<ushort> value, Vector512<ushort> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogical_v512i16_u8")]
        public static extern Vector512<short> ShiftRightLogical(Vector512<short> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogical_v512i16_v128i16")]
        public static extern Vector512<short> ShiftRightLogical(Vector512<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogicalVariable_v512i16_v512u16")]
        public static extern Vector512<short> ShiftRightLogicalVariable(Vector512<short> value, Vector512<ushort> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogical_v512u16_u8")]
        public static extern Vector512<ushort> ShiftRightLogical(Vector512<ushort> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogical_v512u16_v128u16")]
        public static extern Vector512<ushort> ShiftRightLogical(Vector512<ushort> value, Vector128<ushort> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogicalVariable_v512u16_v512u16")]
        public static extern Vector512<ushort> ShiftRightLogicalVariable(Vector512<ushort> value, Vector512<ushort> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightArithmetic_v512i16_u8")]
        public static extern Vector512<short> ShiftRightArithmetic(Vector512<short> value, byte count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightArithmetic_v512i16_v128i16")]
        public static extern Vector512<short> ShiftRightArithmetic(Vector512<short> value, Vector128<short> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightArithmeticVariable_v512i16_v512u16")]
        public static extern Vector512<short> ShiftRightArithmeticVariable(Vector512<short> value, Vector512<ushort> count);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogical128BitLane_v512i8_u8")]
        public static extern Vector512<sbyte> ShiftLeftLogical128BitLane(Vector512<sbyte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogical128BitLane_v512i8_u8")]
        public static extern Vector512<sbyte> ShiftRightLogical128BitLane(Vector512<sbyte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx512BW_Shuffle_v512i8_v512i8")]
        public static extern Vector512<sbyte> Shuffle(Vector512<sbyte> value, Vector512<sbyte> mask);

        [CS2X.Native("cs2x_x86_Avx512BW_AlignRight_v512i8_v512i8_u8")]
        public static extern Vector512<sbyte> AlignRight(Vector512<sbyte> left, Vector512<sbyte> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftLeftLogical128BitLane_v512u8_u8")]
        public static extern Vector512<byte> ShiftLeftLogical128BitLane(Vector512<byte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx512BW_ShiftRightLogical128BitLane_v512u8_u8")]
        public static extern Vector512<byte> ShiftRightLogical128BitLane(Vector512<byte> value, [ConstantExpected] byte numBytes);

        [CS2X.Native("cs2x_x86_Avx512BW_Shuffle_v512u8_v512u8")]
        public static extern Vector512<byte> Shuffle(Vector512<byte> value, Vector512<byte> mask);

        [CS2X.Native("cs2x_x86_Avx512BW_AlignRight_v512u8_v512u8_u8")]
        public static extern Vector512<byte> AlignRight(Vector512<byte> left, Vector512<byte> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Avx512BW_ShuffleHigh_v512i16_u8")]
        public static extern Vector512<short> ShuffleHigh(Vector512<short> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512BW_ShuffleLow_v512i16_u8")]
        public static extern Vector512<short> ShuffleLow(Vector512<short> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512BW_ShuffleHigh_v512u16_u8")]
        public static extern Vector512<ushort> ShuffleHigh(Vector512<ushort> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512BW_ShuffleLow_v512u16_u8")]
        public static extern Vector512<ushort> ShuffleLow(Vector512<ushort> value, [ConstantExpected] byte control);

        [CS2X.Native("cs2x_x86_Avx512BW_SumAbsoluteDifferences_v512u8_v512u8")]
        public static extern Vector512<ushort> SumAbsoluteDifferences(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackHigh_v512i8_v512i8")]
        public static extern Vector512<sbyte> UnpackHigh(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackHigh_v512u8_v512u8")]
        public static extern Vector512<byte> UnpackHigh(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackHigh_v512i16_v512i16")]
        public static extern Vector512<short> UnpackHigh(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackHigh_v512u16_v512u16")]
        public static extern Vector512<ushort> UnpackHigh(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackLow_v512i8_v512i8")]
        public static extern Vector512<sbyte> UnpackLow(Vector512<sbyte> left, Vector512<sbyte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackLow_v512u8_v512u8")]
        public static extern Vector512<byte> UnpackLow(Vector512<byte> left, Vector512<byte> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackLow_v512i16_v512i16")]
        public static extern Vector512<short> UnpackLow(Vector512<short> left, Vector512<short> right);

        [CS2X.Native("cs2x_x86_Avx512BW_UnpackLow_v512u16_v512u16")]
        public static extern Vector512<ushort> UnpackLow(Vector512<ushort> left, Vector512<ushort> right);

        [CS2X.Native("cs2x_x86_Avx512BW_BroadcastScalarToVector512_v128i8")]
        public static extern Vector512<sbyte> BroadcastScalarToVector512(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_BroadcastScalarToVector512_v128u8")]
        public static extern Vector512<byte> BroadcastScalarToVector512(Vector128<byte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_BroadcastScalarToVector512_v128i16")]
        public static extern Vector512<short> BroadcastScalarToVector512(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Avx512BW_BroadcastScalarToVector512_v128u16")]
        public static extern Vector512<ushort> BroadcastScalarToVector512(Vector128<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector512Int16_v256i8")]
        public static extern Vector512<short> ConvertToVector512Int16(Vector256<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector512Int16_v256u8")]
        public static extern Vector512<short> ConvertToVector512Int16(Vector256<byte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector512UInt16_v256i8")]
        public static extern Vector512<ushort> ConvertToVector512UInt16(Vector256<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector512UInt16_v256u8")]
        public static extern Vector512<ushort> ConvertToVector512UInt16(Vector256<byte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector256Byte_v512i16")]
        public static extern Vector256<byte> ConvertToVector256Byte(Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector256Byte_v512u16")]
        public static extern Vector256<byte> ConvertToVector256Byte(Vector512<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector256SByte_v512i16")]
        public static extern Vector256<sbyte> ConvertToVector256SByte(Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector256SByte_v512u16")]
        public static extern Vector256<sbyte> ConvertToVector256SByte(Vector512<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector256SByteWithSaturation_v512i16")]
        public static extern Vector256<sbyte> ConvertToVector256SByteWithSaturation(Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512BW_ConvertToVector256ByteWithSaturation_v512u16")]
        public static extern Vector256<byte> ConvertToVector256ByteWithSaturation(Vector512<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512BW_PermuteVar32x16_v512i16_v512i16")]
        public static extern Vector512<short> PermuteVar32x16(Vector512<short> left, Vector512<short> control);

        [CS2X.Native("cs2x_x86_Avx512BW_PermuteVar32x16_v512u16_v512u16")]
        public static extern Vector512<ushort> PermuteVar32x16(Vector512<ushort> left, Vector512<ushort> control);

        [CS2X.Native("cs2x_x86_Avx512BW_PermuteVar32x16x2_v512i16_v512i16_v512i16")]
        public static extern Vector512<short> PermuteVar32x16x2(Vector512<short> lower, Vector512<short> indices, Vector512<short> upper);

        [CS2X.Native("cs2x_x86_Avx512BW_PermuteVar32x16x2_v512u16_v512u16_v512u16")]
        public static extern Vector512<ushort> PermuteVar32x16x2(Vector512<ushort> lower, Vector512<ushort> indices, Vector512<ushort> upper);

        [CS2X.Native("cs2x_x86_Avx512BW_MoveMask_v256u8")]
        public static new extern int MoveMask(Vector256<byte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_MoveMask_v256i8")]
        public static new extern int MoveMask(Vector256<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_MoveMask_v512u8")]
        public static extern long MoveMask(Vector512<byte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_MoveMask_v512i16")]
        public static extern int MoveMask(Vector512<short> value);

        [CS2X.Native("cs2x_x86_Avx512BW_MoveMask_v512i8")]
        public static extern long MoveMask(Vector512<sbyte> value);

        [CS2X.Native("cs2x_x86_Avx512BW_MoveMask_v512u16")]
        public static extern int MoveMask(Vector512<ushort> value);

        [CS2X.Native("cs2x_x86_Avx512BW_SumAbsoluteDifferencesInBlock32_v512u8_v512u8_u8")]
        public static extern Vector512<ushort> SumAbsoluteDifferencesInBlock32(Vector512<byte> left, Vector512<byte> right, [ConstantExpected] byte control);

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512bw")]
        public new abstract class VL : Avx512F.VL
        {
            internal VL() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512BW_VL_IsSupported")] get; }

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v256i8_v256i8")]
            public static extern Vector256<sbyte> CompareEqual(Vector256<sbyte> left, Vector256<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v256u8_v256u8")]
            public static extern Vector256<byte> CompareEqual(Vector256<byte> left, Vector256<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v256i16_v256i16")]
            public static extern Vector256<short> CompareEqual(Vector256<short> left, Vector256<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v256u16_v256u16")]
            public static extern Vector256<ushort> CompareEqual(Vector256<ushort> left, Vector256<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v256i8_v256i8")]
            public static extern Vector256<sbyte> CompareGreaterThan(Vector256<sbyte> left, Vector256<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v256u8_v256u8")]
            public static extern Vector256<byte> CompareGreaterThan(Vector256<byte> left, Vector256<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v256i16_v256i16")]
            public static extern Vector256<short> CompareGreaterThan(Vector256<short> left, Vector256<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v256u16_v256u16")]
            public static extern Vector256<ushort> CompareGreaterThan(Vector256<ushort> left, Vector256<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v256i8_v256i8")]
            public static extern Vector256<sbyte> CompareGreaterThanOrEqual(Vector256<sbyte> left, Vector256<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v256u8_v256u8")]
            public static extern Vector256<byte> CompareGreaterThanOrEqual(Vector256<byte> left, Vector256<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v256i16_v256i16")]
            public static extern Vector256<short> CompareGreaterThanOrEqual(Vector256<short> left, Vector256<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v256u16_v256u16")]
            public static extern Vector256<ushort> CompareGreaterThanOrEqual(Vector256<ushort> left, Vector256<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v256i8_v256i8")]
            public static extern Vector256<sbyte> CompareLessThan(Vector256<sbyte> left, Vector256<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v256u8_v256u8")]
            public static extern Vector256<byte> CompareLessThan(Vector256<byte> left, Vector256<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v256i16_v256i16")]
            public static extern Vector256<short> CompareLessThan(Vector256<short> left, Vector256<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v256u16_v256u16")]
            public static extern Vector256<ushort> CompareLessThan(Vector256<ushort> left, Vector256<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v256i8_v256i8")]
            public static extern Vector256<sbyte> CompareLessThanOrEqual(Vector256<sbyte> left, Vector256<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v256u8_v256u8")]
            public static extern Vector256<byte> CompareLessThanOrEqual(Vector256<byte> left, Vector256<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v256i16_v256i16")]
            public static extern Vector256<short> CompareLessThanOrEqual(Vector256<short> left, Vector256<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v256u16_v256u16")]
            public static extern Vector256<ushort> CompareLessThanOrEqual(Vector256<ushort> left, Vector256<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v256i8_v256i8")]
            public static extern Vector256<sbyte> CompareNotEqual(Vector256<sbyte> left, Vector256<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v256u8_v256u8")]
            public static extern Vector256<byte> CompareNotEqual(Vector256<byte> left, Vector256<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v256i16_v256i16")]
            public static extern Vector256<short> CompareNotEqual(Vector256<short> left, Vector256<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v256u16_v256u16")]
            public static extern Vector256<ushort> CompareNotEqual(Vector256<ushort> left, Vector256<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftLeftLogicalVariable_v256i16_v256u16")]
            public static extern Vector256<short> ShiftLeftLogicalVariable(Vector256<short> value, Vector256<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftLeftLogicalVariable_v256u16_v256u16")]
            public static extern Vector256<ushort> ShiftLeftLogicalVariable(Vector256<ushort> value, Vector256<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftRightLogicalVariable_v256i16_v256u16")]
            public static extern Vector256<short> ShiftRightLogicalVariable(Vector256<short> value, Vector256<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftRightLogicalVariable_v256u16_v256u16")]
            public static extern Vector256<ushort> ShiftRightLogicalVariable(Vector256<ushort> value, Vector256<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftRightArithmeticVariable_v256i16_v256u16")]
            public static extern Vector256<short> ShiftRightArithmeticVariable(Vector256<short> value, Vector256<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar16x16_v256i16_v256i16")]
            public static extern Vector256<short> PermuteVar16x16(Vector256<short> left, Vector256<short> control);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar16x16_v256u16_v256u16")]
            public static extern Vector256<ushort> PermuteVar16x16(Vector256<ushort> left, Vector256<ushort> control);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar16x16x2_v256i16_v256i16_v256i16")]
            public static extern Vector256<short> PermuteVar16x16x2(Vector256<short> lower, Vector256<short> indices, Vector256<short> upper);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar16x16x2_v256u16_v256u16_v256u16")]
            public static extern Vector256<ushort> PermuteVar16x16x2(Vector256<ushort> lower, Vector256<ushort> indices, Vector256<ushort> upper);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128Byte_v256i16")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector256<short> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128Byte_v256u16")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector256<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128SByte_v256i16")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector256<short> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128ByteWithSaturation_v256u16")]
            public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector256<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128SByteWithSaturation_v256i16")]
            public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector256<short> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v128i8_v128i8")]
            public static extern Vector128<sbyte> CompareEqual(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v128u8_v128u8")]
            public static extern Vector128<byte> CompareEqual(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v128i16_v128i16")]
            public static extern Vector128<short> CompareEqual(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareEqual_v128u16_v128u16")]
            public static extern Vector128<ushort> CompareEqual(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v128i8_v128i8")]
            public static extern Vector128<sbyte> CompareGreaterThan(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v128u8_v128u8")]
            public static extern Vector128<byte> CompareGreaterThan(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v128i16_v128i16")]
            public static extern Vector128<short> CompareGreaterThan(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThan_v128u16_v128u16")]
            public static extern Vector128<ushort> CompareGreaterThan(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v128i8_v128i8")]
            public static extern Vector128<sbyte> CompareGreaterThanOrEqual(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v128u8_v128u8")]
            public static extern Vector128<byte> CompareGreaterThanOrEqual(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v128i16_v128i16")]
            public static extern Vector128<short> CompareGreaterThanOrEqual(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareGreaterThanOrEqual_v128u16_v128u16")]
            public static extern Vector128<ushort> CompareGreaterThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v128i8_v128i8")]
            public static extern Vector128<sbyte> CompareLessThan(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v128u8_v128u8")]
            public static extern Vector128<byte> CompareLessThan(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v128i16_v128i16")]
            public static extern Vector128<short> CompareLessThan(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThan_v128u16_v128u16")]
            public static extern Vector128<ushort> CompareLessThan(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v128i8_v128i8")]
            public static extern Vector128<sbyte> CompareLessThanOrEqual(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v128u8_v128u8")]
            public static extern Vector128<byte> CompareLessThanOrEqual(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v128i16_v128i16")]
            public static extern Vector128<short> CompareLessThanOrEqual(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareLessThanOrEqual_v128u16_v128u16")]
            public static extern Vector128<ushort> CompareLessThanOrEqual(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v128i8_v128i8")]
            public static extern Vector128<sbyte> CompareNotEqual(Vector128<sbyte> left, Vector128<sbyte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v128u8_v128u8")]
            public static extern Vector128<byte> CompareNotEqual(Vector128<byte> left, Vector128<byte> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v128i16_v128i16")]
            public static extern Vector128<short> CompareNotEqual(Vector128<short> left, Vector128<short> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_CompareNotEqual_v128u16_v128u16")]
            public static extern Vector128<ushort> CompareNotEqual(Vector128<ushort> left, Vector128<ushort> right);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftLeftLogicalVariable_v128i16_v128u16")]
            public static extern Vector128<short> ShiftLeftLogicalVariable(Vector128<short> value, Vector128<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftLeftLogicalVariable_v128u16_v128u16")]
            public static extern Vector128<ushort> ShiftLeftLogicalVariable(Vector128<ushort> value, Vector128<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftRightLogicalVariable_v128i16_v128u16")]
            public static extern Vector128<short> ShiftRightLogicalVariable(Vector128<short> value, Vector128<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftRightLogicalVariable_v128u16_v128u16")]
            public static extern Vector128<ushort> ShiftRightLogicalVariable(Vector128<ushort> value, Vector128<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ShiftRightArithmeticVariable_v128i16_v128u16")]
            public static extern Vector128<short> ShiftRightArithmeticVariable(Vector128<short> value, Vector128<ushort> count);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar8x16_v128i16_v128i16")]
            public static extern Vector128<short> PermuteVar8x16(Vector128<short> left, Vector128<short> control);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar8x16_v128u16_v128u16")]
            public static extern Vector128<ushort> PermuteVar8x16(Vector128<ushort> left, Vector128<ushort> control);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar8x16x2_v128i16_v128i16_v128i16")]
            public static extern Vector128<short> PermuteVar8x16x2(Vector128<short> lower, Vector128<short> indices, Vector128<short> upper);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_PermuteVar8x16x2_v128u16_v128u16_v128u16")]
            public static extern Vector128<ushort> PermuteVar8x16x2(Vector128<ushort> lower, Vector128<ushort> indices, Vector128<ushort> upper);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128Byte_v128i16")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector128<short> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128Byte_v128u16")]
            public static extern Vector128<byte> ConvertToVector128Byte(Vector128<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128SByte_v128i16")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector128<short> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128ByteWithSaturation_v128u16")]
            public static extern Vector128<byte> ConvertToVector128ByteWithSaturation(Vector128<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128SByteWithSaturation_v128i16")]
            public static extern Vector128<sbyte> ConvertToVector128SByteWithSaturation(Vector128<short> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v128u8_v128u8_v128u8")]
            public static extern Vector128<byte> BlendVariable(Vector128<byte> left, Vector128<byte> right, Vector128<byte> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v128i16_v128i16_v128i16")]
            public static extern Vector128<short> BlendVariable(Vector128<short> left, Vector128<short> right, Vector128<short> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v128i8_v128i8_v128i8")]
            public static extern Vector128<sbyte> BlendVariable(Vector128<sbyte> left, Vector128<sbyte> right, Vector128<sbyte> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v128u16_v128u16_v128u16")]
            public static extern Vector128<ushort> BlendVariable(Vector128<ushort> left, Vector128<ushort> right, Vector128<ushort> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v256u8_v256u8_v256u8")]
            public static extern Vector256<byte> BlendVariable(Vector256<byte> left, Vector256<byte> right, Vector256<byte> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v256i16_v256i16_v256i16")]
            public static extern Vector256<short> BlendVariable(Vector256<short> left, Vector256<short> right, Vector256<short> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v256i8_v256i8_v256i8")]
            public static extern Vector256<sbyte> BlendVariable(Vector256<sbyte> left, Vector256<sbyte> right, Vector256<sbyte> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_BlendVariable_v256u16_v256u16_v256u16")]
            public static extern Vector256<ushort> BlendVariable(Vector256<ushort> left, Vector256<ushort> right, Vector256<ushort> mask);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_SumAbsoluteDifferencesInBlock32_v128u8_v128u8_u8")]
            public static extern Vector128<ushort> SumAbsoluteDifferencesInBlock32(Vector128<byte> left, Vector128<byte> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_SumAbsoluteDifferencesInBlock32_v256u8_v256u8_u8")]
            public static extern Vector256<ushort> SumAbsoluteDifferencesInBlock32(Vector256<byte> left, Vector256<byte> right, [ConstantExpected] byte control);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128SByte_v128u16")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector128<ushort> value);

            [CS2X.Native("cs2x_x86_Avx512BW_VL_ConvertToVector128SByte_v256u16")]
            public static extern Vector128<sbyte> ConvertToVector128SByte(Vector256<ushort> value);
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v4" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-avx512bw")]
        public new abstract class X64 : Avx512F.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Avx512BW_X64_IsSupported")] get; }
        }
    }
}

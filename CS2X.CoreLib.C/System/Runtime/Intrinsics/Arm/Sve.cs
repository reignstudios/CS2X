// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of Native/cs2x_intrinsics_arm_sve.h it names, which is one instruction of SVE. A change is made in
// the generator's output by hand, here and in the header, or by writing such a generator again (AGENTS.md,
// "Vectors and SIMD"). The methods of .NET that take a pointer or read memory at addresses are not here: CS2X
// has no pointers.
//
// A vector is a Vector<T>, which has 128 bits in a program with SVE: the program is built for registers of
// that width and asks the system for it when it starts. A mask is a vector too, as in .NET: an element with
// any bit set is true, and a method that returns a mask sets all bits of its true elements. An immediate
// operand is a number like any other here, and a method throws ArgumentOutOfRangeException outside its range.

using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace System.Runtime.Intrinsics.Arm
{
    /// <summary>The Scalable Vector Extension (SVE). IsSupported is true in a build with "--simd-extension sve" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sve")]
    public abstract class Sve : AdvSimd
    {
        internal Sve() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sve_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareGreaterThan_vtf64_vtf64")]
        public static extern Vector<double> AbsoluteCompareGreaterThan(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareGreaterThan_vtf32_vtf32")]
        public static extern Vector<float> AbsoluteCompareGreaterThan(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareGreaterThanOrEqual_vtf64_vtf64")]
        public static extern Vector<double> AbsoluteCompareGreaterThanOrEqual(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareGreaterThanOrEqual_vtf32_vtf32")]
        public static extern Vector<float> AbsoluteCompareGreaterThanOrEqual(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareLessThan_vtf64_vtf64")]
        public static extern Vector<double> AbsoluteCompareLessThan(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareLessThan_vtf32_vtf32")]
        public static extern Vector<float> AbsoluteCompareLessThan(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareLessThanOrEqual_vtf64_vtf64")]
        public static extern Vector<double> AbsoluteCompareLessThanOrEqual(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteCompareLessThanOrEqual_vtf32_vtf32")]
        public static extern Vector<float> AbsoluteCompareLessThanOrEqual(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vtu8")]
        public static extern Vector<byte> BooleanNot(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vti32")]
        public static extern Vector<int> BooleanNot(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vti64")]
        public static extern Vector<long> BooleanNot(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vti8")]
        public static extern Vector<sbyte> BooleanNot(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vti16")]
        public static extern Vector<short> BooleanNot(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vtu32")]
        public static extern Vector<uint> BooleanNot(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vtu64")]
        public static extern Vector<ulong> BooleanNot(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_BooleanNot_vtu16")]
        public static extern Vector<ushort> BooleanNot(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_Compute16BitAddresses_vtu32_vti32")]
        public static extern Vector<uint> Compute16BitAddresses(Vector<uint> bases, Vector<int> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute16BitAddresses_vtu32_vtu32")]
        public static extern Vector<uint> Compute16BitAddresses(Vector<uint> bases, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute16BitAddresses_vtu64_vti64")]
        public static extern Vector<ulong> Compute16BitAddresses(Vector<ulong> bases, Vector<long> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute16BitAddresses_vtu64_vtu64")]
        public static extern Vector<ulong> Compute16BitAddresses(Vector<ulong> bases, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute32BitAddresses_vtu32_vti32")]
        public static extern Vector<uint> Compute32BitAddresses(Vector<uint> bases, Vector<int> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute32BitAddresses_vtu32_vtu32")]
        public static extern Vector<uint> Compute32BitAddresses(Vector<uint> bases, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute32BitAddresses_vtu64_vti64")]
        public static extern Vector<ulong> Compute32BitAddresses(Vector<ulong> bases, Vector<long> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute32BitAddresses_vtu64_vtu64")]
        public static extern Vector<ulong> Compute32BitAddresses(Vector<ulong> bases, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute64BitAddresses_vtu32_vti32")]
        public static extern Vector<uint> Compute64BitAddresses(Vector<uint> bases, Vector<int> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute64BitAddresses_vtu32_vtu32")]
        public static extern Vector<uint> Compute64BitAddresses(Vector<uint> bases, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute64BitAddresses_vtu64_vti64")]
        public static extern Vector<ulong> Compute64BitAddresses(Vector<ulong> bases, Vector<long> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute64BitAddresses_vtu64_vtu64")]
        public static extern Vector<ulong> Compute64BitAddresses(Vector<ulong> bases, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute8BitAddresses_vtu32_vti32")]
        public static extern Vector<uint> Compute8BitAddresses(Vector<uint> bases, Vector<int> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute8BitAddresses_vtu32_vtu32")]
        public static extern Vector<uint> Compute8BitAddresses(Vector<uint> bases, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute8BitAddresses_vtu64_vti64")]
        public static extern Vector<ulong> Compute8BitAddresses(Vector<ulong> bases, Vector<long> indices);

        [CS2X.Native("cs2x_arm_Sve_Compute8BitAddresses_vtu64_vtu64")]
        public static extern Vector<ulong> Compute8BitAddresses(Vector<ulong> bases, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> ConditionalExtractAfterLastActiveElement(Vector<byte> mask, Vector<byte> defaultScalar, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu8_u8_vtu8")]
        public static extern byte ConditionalExtractAfterLastActiveElement(Vector<byte> mask, byte defaultValue, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtf64_vtf64_vtf64")]
        public static extern Vector<double> ConditionalExtractAfterLastActiveElement(Vector<double> mask, Vector<double> defaultScalar, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtf64_f64_vtf64")]
        public static extern double ConditionalExtractAfterLastActiveElement(Vector<double> mask, double defaultValue, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtf32_vtf32_vtf32")]
        public static extern Vector<float> ConditionalExtractAfterLastActiveElement(Vector<float> mask, Vector<float> defaultScalar, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtf32_f32_vtf32")]
        public static extern float ConditionalExtractAfterLastActiveElement(Vector<float> mask, float defaultValue, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti32_vti32_vti32")]
        public static extern Vector<int> ConditionalExtractAfterLastActiveElement(Vector<int> mask, Vector<int> defaultScalar, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti32_i32_vti32")]
        public static extern int ConditionalExtractAfterLastActiveElement(Vector<int> mask, int defaultValue, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti64_vti64_vti64")]
        public static extern Vector<long> ConditionalExtractAfterLastActiveElement(Vector<long> mask, Vector<long> defaultScalar, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti64_i64_vti64")]
        public static extern long ConditionalExtractAfterLastActiveElement(Vector<long> mask, long defaultValue, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti8_vti8_vti8")]
        public static extern Vector<sbyte> ConditionalExtractAfterLastActiveElement(Vector<sbyte> mask, Vector<sbyte> defaultScalar, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti8_i8_vti8")]
        public static extern sbyte ConditionalExtractAfterLastActiveElement(Vector<sbyte> mask, sbyte defaultValue, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti16_vti16_vti16")]
        public static extern Vector<short> ConditionalExtractAfterLastActiveElement(Vector<short> mask, Vector<short> defaultScalar, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vti16_i16_vti16")]
        public static extern short ConditionalExtractAfterLastActiveElement(Vector<short> mask, short defaultValue, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> ConditionalExtractAfterLastActiveElement(Vector<uint> mask, Vector<uint> defaultScalar, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu32_u32_vtu32")]
        public static extern uint ConditionalExtractAfterLastActiveElement(Vector<uint> mask, uint defaultValue, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> ConditionalExtractAfterLastActiveElement(Vector<ulong> mask, Vector<ulong> defaultScalar, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu64_u64_vtu64")]
        public static extern ulong ConditionalExtractAfterLastActiveElement(Vector<ulong> mask, ulong defaultValue, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> ConditionalExtractAfterLastActiveElement(Vector<ushort> mask, Vector<ushort> defaultScalar, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElement_vtu16_u16_vtu16")]
        public static extern ushort ConditionalExtractAfterLastActiveElement(Vector<ushort> mask, ushort defaultValue, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<byte> mask, Vector<byte> defaultValues, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vtf64_vtf64_vtf64")]
        public static extern Vector<double> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<double> mask, Vector<double> defaultValues, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vtf32_vtf32_vtf32")]
        public static extern Vector<float> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<float> mask, Vector<float> defaultValues, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vti32_vti32_vti32")]
        public static extern Vector<int> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<int> mask, Vector<int> defaultValues, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vti64_vti64_vti64")]
        public static extern Vector<long> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<long> mask, Vector<long> defaultValues, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vti8_vti8_vti8")]
        public static extern Vector<sbyte> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<sbyte> mask, Vector<sbyte> defaultValues, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vti16_vti16_vti16")]
        public static extern Vector<short> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<short> mask, Vector<short> defaultValues, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<uint> mask, Vector<uint> defaultValues, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<ulong> mask, Vector<ulong> defaultValues, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractAfterLastActiveElementAndReplicate_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> ConditionalExtractAfterLastActiveElementAndReplicate(Vector<ushort> mask, Vector<ushort> defaultValues, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> ConditionalExtractLastActiveElement(Vector<byte> mask, Vector<byte> defaultScalar, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu8_u8_vtu8")]
        public static extern byte ConditionalExtractLastActiveElement(Vector<byte> mask, byte defaultValue, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtf64_vtf64_vtf64")]
        public static extern Vector<double> ConditionalExtractLastActiveElement(Vector<double> mask, Vector<double> defaultScalar, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtf64_f64_vtf64")]
        public static extern double ConditionalExtractLastActiveElement(Vector<double> mask, double defaultValue, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtf32_vtf32_vtf32")]
        public static extern Vector<float> ConditionalExtractLastActiveElement(Vector<float> mask, Vector<float> defaultScalar, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtf32_f32_vtf32")]
        public static extern float ConditionalExtractLastActiveElement(Vector<float> mask, float defaultValue, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti32_vti32_vti32")]
        public static extern Vector<int> ConditionalExtractLastActiveElement(Vector<int> mask, Vector<int> defaultScalar, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti32_i32_vti32")]
        public static extern int ConditionalExtractLastActiveElement(Vector<int> mask, int defaultValue, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti64_vti64_vti64")]
        public static extern Vector<long> ConditionalExtractLastActiveElement(Vector<long> mask, Vector<long> defaultScalar, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti64_i64_vti64")]
        public static extern long ConditionalExtractLastActiveElement(Vector<long> mask, long defaultValue, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti8_vti8_vti8")]
        public static extern Vector<sbyte> ConditionalExtractLastActiveElement(Vector<sbyte> mask, Vector<sbyte> defaultScalar, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti8_i8_vti8")]
        public static extern sbyte ConditionalExtractLastActiveElement(Vector<sbyte> mask, sbyte defaultValue, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti16_vti16_vti16")]
        public static extern Vector<short> ConditionalExtractLastActiveElement(Vector<short> mask, Vector<short> defaultScalar, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vti16_i16_vti16")]
        public static extern short ConditionalExtractLastActiveElement(Vector<short> mask, short defaultValue, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> ConditionalExtractLastActiveElement(Vector<uint> mask, Vector<uint> defaultScalar, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu32_u32_vtu32")]
        public static extern uint ConditionalExtractLastActiveElement(Vector<uint> mask, uint defaultValue, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> ConditionalExtractLastActiveElement(Vector<ulong> mask, Vector<ulong> defaultScalar, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu64_u64_vtu64")]
        public static extern ulong ConditionalExtractLastActiveElement(Vector<ulong> mask, ulong defaultValue, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> ConditionalExtractLastActiveElement(Vector<ushort> mask, Vector<ushort> defaultScalar, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElement_vtu16_u16_vtu16")]
        public static extern ushort ConditionalExtractLastActiveElement(Vector<ushort> mask, ushort defaultValue, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> ConditionalExtractLastActiveElementAndReplicate(Vector<byte> mask, Vector<byte> defaultValues, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vtf64_vtf64_vtf64")]
        public static extern Vector<double> ConditionalExtractLastActiveElementAndReplicate(Vector<double> mask, Vector<double> defaultValues, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vtf32_vtf32_vtf32")]
        public static extern Vector<float> ConditionalExtractLastActiveElementAndReplicate(Vector<float> mask, Vector<float> defaultValues, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vti32_vti32_vti32")]
        public static extern Vector<int> ConditionalExtractLastActiveElementAndReplicate(Vector<int> mask, Vector<int> defaultValues, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vti64_vti64_vti64")]
        public static extern Vector<long> ConditionalExtractLastActiveElementAndReplicate(Vector<long> mask, Vector<long> defaultValues, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vti8_vti8_vti8")]
        public static extern Vector<sbyte> ConditionalExtractLastActiveElementAndReplicate(Vector<sbyte> mask, Vector<sbyte> defaultValues, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vti16_vti16_vti16")]
        public static extern Vector<short> ConditionalExtractLastActiveElementAndReplicate(Vector<short> mask, Vector<short> defaultValues, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> ConditionalExtractLastActiveElementAndReplicate(Vector<uint> mask, Vector<uint> defaultValues, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> ConditionalExtractLastActiveElementAndReplicate(Vector<ulong> mask, Vector<ulong> defaultValues, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ConditionalExtractLastActiveElementAndReplicate_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> ConditionalExtractLastActiveElementAndReplicate(Vector<ushort> mask, Vector<ushort> defaultValues, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ConvertToDouble_vtf32")]
        public static extern Vector<double> ConvertToDouble(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToDouble_vti32")]
        public static extern Vector<double> ConvertToDouble(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToDouble_vti64")]
        public static extern Vector<double> ConvertToDouble(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToDouble_vtu32")]
        public static extern Vector<double> ConvertToDouble(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToDouble_vtu64")]
        public static extern Vector<double> ConvertToDouble(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToInt32_vtf64")]
        public static extern Vector<int> ConvertToInt32(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToInt32_vtf32")]
        public static extern Vector<int> ConvertToInt32(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToInt64_vtf64")]
        public static extern Vector<long> ConvertToInt64(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToInt64_vtf32")]
        public static extern Vector<long> ConvertToInt64(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToSingle_vtf64")]
        public static extern Vector<float> ConvertToSingle(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToSingle_vti32")]
        public static extern Vector<float> ConvertToSingle(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToSingle_vti64")]
        public static extern Vector<float> ConvertToSingle(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToSingle_vtu32")]
        public static extern Vector<float> ConvertToSingle(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToSingle_vtu64")]
        public static extern Vector<float> ConvertToSingle(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToUInt32_vtf64")]
        public static extern Vector<uint> ConvertToUInt32(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToUInt32_vtf32")]
        public static extern Vector<uint> ConvertToUInt32(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToUInt64_vtf64")]
        public static extern Vector<ulong> ConvertToUInt64(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ConvertToUInt64_vtf32")]
        public static extern Vector<ulong> ConvertToUInt64(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vtu8_vtu8")]
        public static extern Vector<byte> CreateBreakAfterMask(Vector<byte> totalMask, Vector<byte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vtf64_vtf64")]
        public static extern Vector<double> CreateBreakAfterMask(Vector<double> totalMask, Vector<double> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vtf32_vtf32")]
        public static extern Vector<float> CreateBreakAfterMask(Vector<float> totalMask, Vector<float> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vti32_vti32")]
        public static extern Vector<int> CreateBreakAfterMask(Vector<int> totalMask, Vector<int> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vti64_vti64")]
        public static extern Vector<long> CreateBreakAfterMask(Vector<long> totalMask, Vector<long> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vti8_vti8")]
        public static extern Vector<sbyte> CreateBreakAfterMask(Vector<sbyte> totalMask, Vector<sbyte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vti16_vti16")]
        public static extern Vector<short> CreateBreakAfterMask(Vector<short> totalMask, Vector<short> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vtu32_vtu32")]
        public static extern Vector<uint> CreateBreakAfterMask(Vector<uint> totalMask, Vector<uint> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vtu64_vtu64")]
        public static extern Vector<ulong> CreateBreakAfterMask(Vector<ulong> totalMask, Vector<ulong> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterMask_vtu16_vtu16")]
        public static extern Vector<ushort> CreateBreakAfterMask(Vector<ushort> totalMask, Vector<ushort> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> CreateBreakAfterPropagateMask(Vector<byte> mask, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vtf64_vtf64_vtf64")]
        public static extern Vector<double> CreateBreakAfterPropagateMask(Vector<double> mask, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vtf32_vtf32_vtf32")]
        public static extern Vector<float> CreateBreakAfterPropagateMask(Vector<float> mask, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vti32_vti32_vti32")]
        public static extern Vector<int> CreateBreakAfterPropagateMask(Vector<int> mask, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vti64_vti64_vti64")]
        public static extern Vector<long> CreateBreakAfterPropagateMask(Vector<long> mask, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vti8_vti8_vti8")]
        public static extern Vector<sbyte> CreateBreakAfterPropagateMask(Vector<sbyte> mask, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vti16_vti16_vti16")]
        public static extern Vector<short> CreateBreakAfterPropagateMask(Vector<short> mask, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> CreateBreakAfterPropagateMask(Vector<uint> mask, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> CreateBreakAfterPropagateMask(Vector<ulong> mask, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakAfterPropagateMask_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> CreateBreakAfterPropagateMask(Vector<ushort> mask, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vtu8_vtu8")]
        public static extern Vector<byte> CreateBreakBeforeMask(Vector<byte> totalMask, Vector<byte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vtf64_vtf64")]
        public static extern Vector<double> CreateBreakBeforeMask(Vector<double> totalMask, Vector<double> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vtf32_vtf32")]
        public static extern Vector<float> CreateBreakBeforeMask(Vector<float> totalMask, Vector<float> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vti32_vti32")]
        public static extern Vector<int> CreateBreakBeforeMask(Vector<int> totalMask, Vector<int> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vti64_vti64")]
        public static extern Vector<long> CreateBreakBeforeMask(Vector<long> totalMask, Vector<long> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vti8_vti8")]
        public static extern Vector<sbyte> CreateBreakBeforeMask(Vector<sbyte> totalMask, Vector<sbyte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vti16_vti16")]
        public static extern Vector<short> CreateBreakBeforeMask(Vector<short> totalMask, Vector<short> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vtu32_vtu32")]
        public static extern Vector<uint> CreateBreakBeforeMask(Vector<uint> totalMask, Vector<uint> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vtu64_vtu64")]
        public static extern Vector<ulong> CreateBreakBeforeMask(Vector<ulong> totalMask, Vector<ulong> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforeMask_vtu16_vtu16")]
        public static extern Vector<ushort> CreateBreakBeforeMask(Vector<ushort> totalMask, Vector<ushort> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> CreateBreakBeforePropagateMask(Vector<byte> mask, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vtf64_vtf64_vtf64")]
        public static extern Vector<double> CreateBreakBeforePropagateMask(Vector<double> mask, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vtf32_vtf32_vtf32")]
        public static extern Vector<float> CreateBreakBeforePropagateMask(Vector<float> mask, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vti32_vti32_vti32")]
        public static extern Vector<int> CreateBreakBeforePropagateMask(Vector<int> mask, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vti64_vti64_vti64")]
        public static extern Vector<long> CreateBreakBeforePropagateMask(Vector<long> mask, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vti8_vti8_vti8")]
        public static extern Vector<sbyte> CreateBreakBeforePropagateMask(Vector<sbyte> mask, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vti16_vti16_vti16")]
        public static extern Vector<short> CreateBreakBeforePropagateMask(Vector<short> mask, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> CreateBreakBeforePropagateMask(Vector<uint> mask, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> CreateBreakBeforePropagateMask(Vector<ulong> mask, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakBeforePropagateMask_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> CreateBreakBeforePropagateMask(Vector<ushort> mask, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vtu8_vtu8")]
        public static extern Vector<byte> CreateBreakPropagateMask(Vector<byte> totalMask, Vector<byte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vtf64_vtf64")]
        public static extern Vector<double> CreateBreakPropagateMask(Vector<double> totalMask, Vector<double> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vtf32_vtf32")]
        public static extern Vector<float> CreateBreakPropagateMask(Vector<float> totalMask, Vector<float> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vti32_vti32")]
        public static extern Vector<int> CreateBreakPropagateMask(Vector<int> totalMask, Vector<int> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vti64_vti64")]
        public static extern Vector<long> CreateBreakPropagateMask(Vector<long> totalMask, Vector<long> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vti8_vti8")]
        public static extern Vector<sbyte> CreateBreakPropagateMask(Vector<sbyte> totalMask, Vector<sbyte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vti16_vti16")]
        public static extern Vector<short> CreateBreakPropagateMask(Vector<short> totalMask, Vector<short> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vtu32_vtu32")]
        public static extern Vector<uint> CreateBreakPropagateMask(Vector<uint> totalMask, Vector<uint> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vtu64_vtu64")]
        public static extern Vector<ulong> CreateBreakPropagateMask(Vector<ulong> totalMask, Vector<ulong> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateBreakPropagateMask_vtu16_vtu16")]
        public static extern Vector<ushort> CreateBreakPropagateMask(Vector<ushort> totalMask, Vector<ushort> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vtu8_vtu8")]
        public static extern Vector<byte> CreateMaskForFirstActiveElement(Vector<byte> totalMask, Vector<byte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vtf64_vtf64")]
        public static extern Vector<double> CreateMaskForFirstActiveElement(Vector<double> totalMask, Vector<double> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vtf32_vtf32")]
        public static extern Vector<float> CreateMaskForFirstActiveElement(Vector<float> totalMask, Vector<float> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vti32_vti32")]
        public static extern Vector<int> CreateMaskForFirstActiveElement(Vector<int> totalMask, Vector<int> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vti64_vti64")]
        public static extern Vector<long> CreateMaskForFirstActiveElement(Vector<long> totalMask, Vector<long> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vti8_vti8")]
        public static extern Vector<sbyte> CreateMaskForFirstActiveElement(Vector<sbyte> totalMask, Vector<sbyte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vti16_vti16")]
        public static extern Vector<short> CreateMaskForFirstActiveElement(Vector<short> totalMask, Vector<short> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vtu32_vtu32")]
        public static extern Vector<uint> CreateMaskForFirstActiveElement(Vector<uint> totalMask, Vector<uint> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vtu64_vtu64")]
        public static extern Vector<ulong> CreateMaskForFirstActiveElement(Vector<ulong> totalMask, Vector<ulong> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForFirstActiveElement_vtu16_vtu16")]
        public static extern Vector<ushort> CreateMaskForFirstActiveElement(Vector<ushort> totalMask, Vector<ushort> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForNextActiveElement_vtu8_vtu8")]
        public static extern Vector<byte> CreateMaskForNextActiveElement(Vector<byte> totalMask, Vector<byte> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForNextActiveElement_vtu32_vtu32")]
        public static extern Vector<uint> CreateMaskForNextActiveElement(Vector<uint> totalMask, Vector<uint> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForNextActiveElement_vtu64_vtu64")]
        public static extern Vector<ulong> CreateMaskForNextActiveElement(Vector<ulong> totalMask, Vector<ulong> fromMask);

        [CS2X.Native("cs2x_arm_Sve_CreateMaskForNextActiveElement_vtu16_vtu16")]
        public static extern Vector<ushort> CreateMaskForNextActiveElement(Vector<ushort> totalMask, Vector<ushort> fromMask);

        [CS2X.Native("cs2x_arm_Sve_DotProduct_vti32_vti8_vti8")]
        public static extern Vector<int> DotProduct(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_DotProduct_vti64_vti16_vti16")]
        public static extern Vector<long> DotProduct(Vector<long> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_DotProduct_vtu32_vtu8_vtu8")]
        public static extern Vector<uint> DotProduct(Vector<uint> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_DotProduct_vtu64_vtu16_vtu16")]
        public static extern Vector<ulong> DotProduct(Vector<ulong> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vtu8_vtu8")]
        public static extern Vector<byte> ExtractAfterLastActiveElement(Vector<byte> mask, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vtf64_vtf64")]
        public static extern Vector<double> ExtractAfterLastActiveElement(Vector<double> mask, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vtf32_vtf32")]
        public static extern Vector<float> ExtractAfterLastActiveElement(Vector<float> mask, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vti32_vti32")]
        public static extern Vector<int> ExtractAfterLastActiveElement(Vector<int> mask, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vti64_vti64")]
        public static extern Vector<long> ExtractAfterLastActiveElement(Vector<long> mask, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vti8_vti8")]
        public static extern Vector<sbyte> ExtractAfterLastActiveElement(Vector<sbyte> mask, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vti16_vti16")]
        public static extern Vector<short> ExtractAfterLastActiveElement(Vector<short> mask, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vtu32_vtu32")]
        public static extern Vector<uint> ExtractAfterLastActiveElement(Vector<uint> mask, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vtu64_vtu64")]
        public static extern Vector<ulong> ExtractAfterLastActiveElement(Vector<ulong> mask, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElement_vtu16_vtu16")]
        public static extern Vector<ushort> ExtractAfterLastActiveElement(Vector<ushort> mask, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vtu8_vtu8")]
        public static extern byte ExtractAfterLastActiveElementScalar(Vector<byte> mask, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vtf64_vtf64")]
        public static extern double ExtractAfterLastActiveElementScalar(Vector<double> mask, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vtf32_vtf32")]
        public static extern float ExtractAfterLastActiveElementScalar(Vector<float> mask, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vti32_vti32")]
        public static extern int ExtractAfterLastActiveElementScalar(Vector<int> mask, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vti64_vti64")]
        public static extern long ExtractAfterLastActiveElementScalar(Vector<long> mask, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vti8_vti8")]
        public static extern sbyte ExtractAfterLastActiveElementScalar(Vector<sbyte> mask, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vti16_vti16")]
        public static extern short ExtractAfterLastActiveElementScalar(Vector<short> mask, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vtu32_vtu32")]
        public static extern uint ExtractAfterLastActiveElementScalar(Vector<uint> mask, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vtu64_vtu64")]
        public static extern ulong ExtractAfterLastActiveElementScalar(Vector<ulong> mask, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractAfterLastActiveElementScalar_vtu16_vtu16")]
        public static extern ushort ExtractAfterLastActiveElementScalar(Vector<ushort> mask, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vtu8_vtu8")]
        public static extern Vector<byte> ExtractLastActiveElement(Vector<byte> mask, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vtf64_vtf64")]
        public static extern Vector<double> ExtractLastActiveElement(Vector<double> mask, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vtf32_vtf32")]
        public static extern Vector<float> ExtractLastActiveElement(Vector<float> mask, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vti32_vti32")]
        public static extern Vector<int> ExtractLastActiveElement(Vector<int> mask, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vti64_vti64")]
        public static extern Vector<long> ExtractLastActiveElement(Vector<long> mask, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vti8_vti8")]
        public static extern Vector<sbyte> ExtractLastActiveElement(Vector<sbyte> mask, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vti16_vti16")]
        public static extern Vector<short> ExtractLastActiveElement(Vector<short> mask, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vtu32_vtu32")]
        public static extern Vector<uint> ExtractLastActiveElement(Vector<uint> mask, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vtu64_vtu64")]
        public static extern Vector<ulong> ExtractLastActiveElement(Vector<ulong> mask, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElement_vtu16_vtu16")]
        public static extern Vector<ushort> ExtractLastActiveElement(Vector<ushort> mask, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vtu8_vtu8")]
        public static extern byte ExtractLastActiveElementScalar(Vector<byte> mask, Vector<byte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vtf64_vtf64")]
        public static extern double ExtractLastActiveElementScalar(Vector<double> mask, Vector<double> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vtf32_vtf32")]
        public static extern float ExtractLastActiveElementScalar(Vector<float> mask, Vector<float> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vti32_vti32")]
        public static extern int ExtractLastActiveElementScalar(Vector<int> mask, Vector<int> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vti64_vti64")]
        public static extern long ExtractLastActiveElementScalar(Vector<long> mask, Vector<long> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vti8_vti8")]
        public static extern sbyte ExtractLastActiveElementScalar(Vector<sbyte> mask, Vector<sbyte> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vti16_vti16")]
        public static extern short ExtractLastActiveElementScalar(Vector<short> mask, Vector<short> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vtu32_vtu32")]
        public static extern uint ExtractLastActiveElementScalar(Vector<uint> mask, Vector<uint> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vtu64_vtu64")]
        public static extern ulong ExtractLastActiveElementScalar(Vector<ulong> mask, Vector<ulong> data);

        [CS2X.Native("cs2x_arm_Sve_ExtractLastActiveElementScalar_vtu16_vtu16")]
        public static extern ushort ExtractLastActiveElementScalar(Vector<ushort> mask, Vector<ushort> data);

        [CS2X.Native("cs2x_arm_Sve_FloatingPointExponentialAccelerator_vtu32")]
        public static extern Vector<float> FloatingPointExponentialAccelerator(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_FloatingPointExponentialAccelerator_vtu64")]
        public static extern Vector<double> FloatingPointExponentialAccelerator(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplyAddNegated_vtf64_vtf64_vtf64")]
        public static extern Vector<double> FusedMultiplyAddNegated(Vector<double> addend, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplyAddNegated_vtf32_vtf32_vtf32")]
        public static extern Vector<float> FusedMultiplyAddNegated(Vector<float> addend, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplySubtractNegated_vtf64_vtf64_vtf64")]
        public static extern Vector<double> FusedMultiplySubtractNegated(Vector<double> minuend, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplySubtractNegated_vtf32_vtf32_vtf32")]
        public static extern Vector<float> FusedMultiplySubtractNegated(Vector<float> minuend, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_GetFfrByte")]
        public static extern Vector<byte> GetFfrByte();

        [CS2X.Native("cs2x_arm_Sve_GetFfrDouble")]
        public static extern Vector<double> GetFfrDouble();

        [CS2X.Native("cs2x_arm_Sve_GetFfrInt16")]
        public static extern Vector<short> GetFfrInt16();

        [CS2X.Native("cs2x_arm_Sve_GetFfrInt32")]
        public static extern Vector<int> GetFfrInt32();

        [CS2X.Native("cs2x_arm_Sve_GetFfrInt64")]
        public static extern Vector<long> GetFfrInt64();

        [CS2X.Native("cs2x_arm_Sve_GetFfrSByte")]
        public static extern Vector<sbyte> GetFfrSByte();

        [CS2X.Native("cs2x_arm_Sve_GetFfrSingle")]
        public static extern Vector<float> GetFfrSingle();

        [CS2X.Native("cs2x_arm_Sve_GetFfrUInt16")]
        public static extern Vector<ushort> GetFfrUInt16();

        [CS2X.Native("cs2x_arm_Sve_GetFfrUInt32")]
        public static extern Vector<uint> GetFfrUInt32();

        [CS2X.Native("cs2x_arm_Sve_GetFfrUInt64")]
        public static extern Vector<ulong> GetFfrUInt64();

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vtu8_u8")]
        public static extern Vector<byte> InsertIntoShiftedVector(Vector<byte> left, byte right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vtf64_f64")]
        public static extern Vector<double> InsertIntoShiftedVector(Vector<double> left, double right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vtf32_f32")]
        public static extern Vector<float> InsertIntoShiftedVector(Vector<float> left, float right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vti32_i32")]
        public static extern Vector<int> InsertIntoShiftedVector(Vector<int> left, int right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vti64_i64")]
        public static extern Vector<long> InsertIntoShiftedVector(Vector<long> left, long right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vti8_i8")]
        public static extern Vector<sbyte> InsertIntoShiftedVector(Vector<sbyte> left, sbyte right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vti16_i16")]
        public static extern Vector<short> InsertIntoShiftedVector(Vector<short> left, short right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vtu32_u32")]
        public static extern Vector<uint> InsertIntoShiftedVector(Vector<uint> left, uint right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vtu64_u64")]
        public static extern Vector<ulong> InsertIntoShiftedVector(Vector<ulong> left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_InsertIntoShiftedVector_vtu16_u16")]
        public static extern Vector<ushort> InsertIntoShiftedVector(Vector<ushort> left, ushort right);

        [CS2X.Native("cs2x_arm_Sve_LeadingSignCount_vti32")]
        public static extern Vector<uint> LeadingSignCount(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingSignCount_vti64")]
        public static extern Vector<ulong> LeadingSignCount(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingSignCount_vti8")]
        public static extern Vector<byte> LeadingSignCount(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingSignCount_vti16")]
        public static extern Vector<ushort> LeadingSignCount(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vtu8")]
        public static extern Vector<byte> LeadingZeroCount(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vti32")]
        public static extern Vector<uint> LeadingZeroCount(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vti64")]
        public static extern Vector<ulong> LeadingZeroCount(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vti8")]
        public static extern Vector<byte> LeadingZeroCount(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vti16")]
        public static extern Vector<ushort> LeadingZeroCount(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vtu32")]
        public static extern Vector<uint> LeadingZeroCount(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vtu64")]
        public static extern Vector<ulong> LeadingZeroCount(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_LeadingZeroCount_vtu16")]
        public static extern Vector<ushort> LeadingZeroCount(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_MultiplyExtended_vtf64_vtf64")]
        public static extern Vector<double> MultiplyExtended(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyExtended_vtf32_vtf32")]
        public static extern Vector<float> MultiplyExtended(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vtu8")]
        public static extern Vector<byte> PopCount(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vtf64")]
        public static extern Vector<ulong> PopCount(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vtf32")]
        public static extern Vector<uint> PopCount(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vti32")]
        public static extern Vector<uint> PopCount(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vti64")]
        public static extern Vector<ulong> PopCount(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vti8")]
        public static extern Vector<byte> PopCount(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vti16")]
        public static extern Vector<ushort> PopCount(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vtu32")]
        public static extern Vector<uint> PopCount(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vtu64")]
        public static extern Vector<ulong> PopCount(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_PopCount_vtu16")]
        public static extern Vector<ushort> PopCount(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalEstimate_vtf64")]
        public static extern Vector<double> ReciprocalEstimate(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalEstimate_vtf32")]
        public static extern Vector<float> ReciprocalEstimate(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalExponent_vtf64")]
        public static extern Vector<double> ReciprocalExponent(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalExponent_vtf32")]
        public static extern Vector<float> ReciprocalExponent(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalSqrtEstimate_vtf64")]
        public static extern Vector<double> ReciprocalSqrtEstimate(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalSqrtEstimate_vtf32")]
        public static extern Vector<float> ReciprocalSqrtEstimate(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalSqrtStep_vtf64_vtf64")]
        public static extern Vector<double> ReciprocalSqrtStep(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalSqrtStep_vtf32_vtf32")]
        public static extern Vector<float> ReciprocalSqrtStep(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalStep_vtf64_vtf64")]
        public static extern Vector<double> ReciprocalStep(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_ReciprocalStep_vtf32_vtf32")]
        public static extern Vector<float> ReciprocalStep(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vtu8")]
        public static extern Vector<byte> ReverseBits(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vti32")]
        public static extern Vector<int> ReverseBits(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vti64")]
        public static extern Vector<long> ReverseBits(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vti8")]
        public static extern Vector<sbyte> ReverseBits(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vti16")]
        public static extern Vector<short> ReverseBits(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vtu32")]
        public static extern Vector<uint> ReverseBits(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vtu64")]
        public static extern Vector<ulong> ReverseBits(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseBits_vtu16")]
        public static extern Vector<ushort> ReverseBits(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vtu8")]
        public static extern Vector<byte> ReverseElement(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vtf64")]
        public static extern Vector<double> ReverseElement(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vtf32")]
        public static extern Vector<float> ReverseElement(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vti32")]
        public static extern Vector<int> ReverseElement(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vti64")]
        public static extern Vector<long> ReverseElement(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vti8")]
        public static extern Vector<sbyte> ReverseElement(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vti16")]
        public static extern Vector<short> ReverseElement(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vtu32")]
        public static extern Vector<uint> ReverseElement(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vtu64")]
        public static extern Vector<ulong> ReverseElement(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement_vtu16")]
        public static extern Vector<ushort> ReverseElement(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement16_vti32")]
        public static extern Vector<int> ReverseElement16(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement16_vti64")]
        public static extern Vector<long> ReverseElement16(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement16_vtu32")]
        public static extern Vector<uint> ReverseElement16(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement16_vtu64")]
        public static extern Vector<ulong> ReverseElement16(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement32_vti64")]
        public static extern Vector<long> ReverseElement32(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement32_vtu64")]
        public static extern Vector<ulong> ReverseElement32(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement8_vti32")]
        public static extern Vector<int> ReverseElement8(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement8_vti64")]
        public static extern Vector<long> ReverseElement8(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement8_vti16")]
        public static extern Vector<short> ReverseElement8(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement8_vtu32")]
        public static extern Vector<uint> ReverseElement8(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement8_vtu64")]
        public static extern Vector<ulong> ReverseElement8(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ReverseElement8_vtu16")]
        public static extern Vector<ushort> ReverseElement8(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_RoundAwayFromZero_vtf64")]
        public static extern Vector<double> RoundAwayFromZero(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_RoundAwayFromZero_vtf32")]
        public static extern Vector<float> RoundAwayFromZero(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToNearest_vtf64")]
        public static extern Vector<double> RoundToNearest(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToNearest_vtf32")]
        public static extern Vector<float> RoundToNearest(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToNegativeInfinity_vtf64")]
        public static extern Vector<double> RoundToNegativeInfinity(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToNegativeInfinity_vtf32")]
        public static extern Vector<float> RoundToNegativeInfinity(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToPositiveInfinity_vtf64")]
        public static extern Vector<double> RoundToPositiveInfinity(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToPositiveInfinity_vtf32")]
        public static extern Vector<float> RoundToPositiveInfinity(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToZero_vtf64")]
        public static extern Vector<double> RoundToZero(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_RoundToZero_vtf32")]
        public static extern Vector<float> RoundToZero(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_vti32_vti32")]
        public static extern Vector<int> SaturatingDecrementByActiveElementCount(Vector<int> value, Vector<int> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_vti64_vti64")]
        public static extern Vector<long> SaturatingDecrementByActiveElementCount(Vector<long> value, Vector<long> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_vti16_vti16")]
        public static extern Vector<short> SaturatingDecrementByActiveElementCount(Vector<short> value, Vector<short> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_vtu32_vtu32")]
        public static extern Vector<uint> SaturatingDecrementByActiveElementCount(Vector<uint> value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_vtu64_vtu64")]
        public static extern Vector<ulong> SaturatingDecrementByActiveElementCount(Vector<ulong> value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_vtu16_vtu16")]
        public static extern Vector<ushort> SaturatingDecrementByActiveElementCount(Vector<ushort> value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i32_vtu8")]
        public static extern long SaturatingDecrementByActiveElementCount(int value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i32_vtu32")]
        public static extern long SaturatingDecrementByActiveElementCount(int value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i32_vtu64")]
        public static extern long SaturatingDecrementByActiveElementCount(int value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i32_vtu16")]
        public static extern long SaturatingDecrementByActiveElementCount(int value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i64_vtu8")]
        public static extern long SaturatingDecrementByActiveElementCount(long value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i64_vtu32")]
        public static extern long SaturatingDecrementByActiveElementCount(long value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i64_vtu64")]
        public static extern long SaturatingDecrementByActiveElementCount(long value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_i64_vtu16")]
        public static extern long SaturatingDecrementByActiveElementCount(long value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u32_vtu8")]
        public static extern ulong SaturatingDecrementByActiveElementCount(uint value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u32_vtu32")]
        public static extern ulong SaturatingDecrementByActiveElementCount(uint value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u32_vtu64")]
        public static extern ulong SaturatingDecrementByActiveElementCount(uint value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u32_vtu16")]
        public static extern ulong SaturatingDecrementByActiveElementCount(uint value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u64_vtu8")]
        public static extern ulong SaturatingDecrementByActiveElementCount(ulong value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u64_vtu32")]
        public static extern ulong SaturatingDecrementByActiveElementCount(ulong value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u64_vtu64")]
        public static extern ulong SaturatingDecrementByActiveElementCount(ulong value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingDecrementByActiveElementCount_u64_vtu16")]
        public static extern ulong SaturatingDecrementByActiveElementCount(ulong value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_vti32_vti32")]
        public static extern Vector<int> SaturatingIncrementByActiveElementCount(Vector<int> value, Vector<int> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_vti64_vti64")]
        public static extern Vector<long> SaturatingIncrementByActiveElementCount(Vector<long> value, Vector<long> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_vti16_vti16")]
        public static extern Vector<short> SaturatingIncrementByActiveElementCount(Vector<short> value, Vector<short> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_vtu32_vtu32")]
        public static extern Vector<uint> SaturatingIncrementByActiveElementCount(Vector<uint> value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_vtu64_vtu64")]
        public static extern Vector<ulong> SaturatingIncrementByActiveElementCount(Vector<ulong> value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_vtu16_vtu16")]
        public static extern Vector<ushort> SaturatingIncrementByActiveElementCount(Vector<ushort> value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i32_vtu8")]
        public static extern long SaturatingIncrementByActiveElementCount(int value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i32_vtu32")]
        public static extern long SaturatingIncrementByActiveElementCount(int value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i32_vtu64")]
        public static extern long SaturatingIncrementByActiveElementCount(int value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i32_vtu16")]
        public static extern long SaturatingIncrementByActiveElementCount(int value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i64_vtu8")]
        public static extern long SaturatingIncrementByActiveElementCount(long value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i64_vtu32")]
        public static extern long SaturatingIncrementByActiveElementCount(long value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i64_vtu64")]
        public static extern long SaturatingIncrementByActiveElementCount(long value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_i64_vtu16")]
        public static extern long SaturatingIncrementByActiveElementCount(long value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u32_vtu8")]
        public static extern ulong SaturatingIncrementByActiveElementCount(uint value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u32_vtu32")]
        public static extern ulong SaturatingIncrementByActiveElementCount(uint value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u32_vtu64")]
        public static extern ulong SaturatingIncrementByActiveElementCount(uint value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u32_vtu16")]
        public static extern ulong SaturatingIncrementByActiveElementCount(uint value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u64_vtu8")]
        public static extern ulong SaturatingIncrementByActiveElementCount(ulong value, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u64_vtu32")]
        public static extern ulong SaturatingIncrementByActiveElementCount(ulong value, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u64_vtu64")]
        public static extern ulong SaturatingIncrementByActiveElementCount(ulong value, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_SaturatingIncrementByActiveElementCount_u64_vtu16")]
        public static extern ulong SaturatingIncrementByActiveElementCount(ulong value, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_Scale_vtf64_vti64")]
        public static extern Vector<double> Scale(Vector<double> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Scale_vtf32_vti32")]
        public static extern Vector<float> Scale(Vector<float> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vtu8")]
        public static extern void SetFfr(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vtf64")]
        public static extern void SetFfr(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vtf32")]
        public static extern void SetFfr(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vti32")]
        public static extern void SetFfr(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vti64")]
        public static extern void SetFfr(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vti8")]
        public static extern void SetFfr(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vti16")]
        public static extern void SetFfr(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vtu32")]
        public static extern void SetFfr(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vtu64")]
        public static extern void SetFfr(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_SetFfr_vtu16")]
        public static extern void SetFfr(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtend16_vti32")]
        public static extern Vector<int> SignExtend16(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtend16_vti64")]
        public static extern Vector<long> SignExtend16(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtend32_vti64")]
        public static extern Vector<long> SignExtend32(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtend8_vti32")]
        public static extern Vector<int> SignExtend8(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtend8_vti64")]
        public static extern Vector<long> SignExtend8(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtend8_vti16")]
        public static extern Vector<short> SignExtend8(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtendWideningLower_vti32")]
        public static extern Vector<long> SignExtendWideningLower(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtendWideningLower_vti8")]
        public static extern Vector<short> SignExtendWideningLower(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtendWideningLower_vti16")]
        public static extern Vector<int> SignExtendWideningLower(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtendWideningUpper_vti32")]
        public static extern Vector<long> SignExtendWideningUpper(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtendWideningUpper_vti8")]
        public static extern Vector<short> SignExtendWideningUpper(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_SignExtendWideningUpper_vti16")]
        public static extern Vector<int> SignExtendWideningUpper(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_Splice_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> Splice(Vector<byte> mask, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vtf64_vtf64_vtf64")]
        public static extern Vector<double> Splice(Vector<double> mask, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vtf32_vtf32_vtf32")]
        public static extern Vector<float> Splice(Vector<float> mask, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vti32_vti32_vti32")]
        public static extern Vector<int> Splice(Vector<int> mask, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vti64_vti64_vti64")]
        public static extern Vector<long> Splice(Vector<long> mask, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vti8_vti8_vti8")]
        public static extern Vector<sbyte> Splice(Vector<sbyte> mask, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vti16_vti16_vti16")]
        public static extern Vector<short> Splice(Vector<short> mask, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> Splice(Vector<uint> mask, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> Splice(Vector<ulong> mask, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Splice_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> Splice(Vector<ushort> mask, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vtu8_vtu8")]
        public static extern Vector<byte> TransposeEven(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vtf64_vtf64")]
        public static extern Vector<double> TransposeEven(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vtf32_vtf32")]
        public static extern Vector<float> TransposeEven(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vti32_vti32")]
        public static extern Vector<int> TransposeEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vti64_vti64")]
        public static extern Vector<long> TransposeEven(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vti8_vti8")]
        public static extern Vector<sbyte> TransposeEven(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vti16_vti16")]
        public static extern Vector<short> TransposeEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vtu32_vtu32")]
        public static extern Vector<uint> TransposeEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vtu64_vtu64")]
        public static extern Vector<ulong> TransposeEven(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeEven_vtu16_vtu16")]
        public static extern Vector<ushort> TransposeEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vtu8_vtu8")]
        public static extern Vector<byte> TransposeOdd(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vtf64_vtf64")]
        public static extern Vector<double> TransposeOdd(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vtf32_vtf32")]
        public static extern Vector<float> TransposeOdd(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vti32_vti32")]
        public static extern Vector<int> TransposeOdd(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vti64_vti64")]
        public static extern Vector<long> TransposeOdd(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vti8_vti8")]
        public static extern Vector<sbyte> TransposeOdd(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vti16_vti16")]
        public static extern Vector<short> TransposeOdd(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vtu32_vtu32")]
        public static extern Vector<uint> TransposeOdd(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vtu64_vtu64")]
        public static extern Vector<ulong> TransposeOdd(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_TransposeOdd_vtu16_vtu16")]
        public static extern Vector<ushort> TransposeOdd(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_TrigonometricSelectCoefficient_vtf64_vtu64")]
        public static extern Vector<double> TrigonometricSelectCoefficient(Vector<double> value, Vector<ulong> selector);

        [CS2X.Native("cs2x_arm_Sve_TrigonometricSelectCoefficient_vtf32_vtu32")]
        public static extern Vector<float> TrigonometricSelectCoefficient(Vector<float> value, Vector<uint> selector);

        [CS2X.Native("cs2x_arm_Sve_TrigonometricStartingValue_vtf64_vtu64")]
        public static extern Vector<double> TrigonometricStartingValue(Vector<double> value, Vector<ulong> sign);

        [CS2X.Native("cs2x_arm_Sve_TrigonometricStartingValue_vtf32_vtu32")]
        public static extern Vector<float> TrigonometricStartingValue(Vector<float> value, Vector<uint> sign);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vtu8_vtu8")]
        public static extern Vector<byte> UnzipEven(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vtf64_vtf64")]
        public static extern Vector<double> UnzipEven(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vtf32_vtf32")]
        public static extern Vector<float> UnzipEven(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vti32_vti32")]
        public static extern Vector<int> UnzipEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vti64_vti64")]
        public static extern Vector<long> UnzipEven(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vti8_vti8")]
        public static extern Vector<sbyte> UnzipEven(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vti16_vti16")]
        public static extern Vector<short> UnzipEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vtu32_vtu32")]
        public static extern Vector<uint> UnzipEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vtu64_vtu64")]
        public static extern Vector<ulong> UnzipEven(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipEven_vtu16_vtu16")]
        public static extern Vector<ushort> UnzipEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vtu8_vtu8")]
        public static extern Vector<byte> UnzipOdd(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vtf64_vtf64")]
        public static extern Vector<double> UnzipOdd(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vtf32_vtf32")]
        public static extern Vector<float> UnzipOdd(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vti32_vti32")]
        public static extern Vector<int> UnzipOdd(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vti64_vti64")]
        public static extern Vector<long> UnzipOdd(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vti8_vti8")]
        public static extern Vector<sbyte> UnzipOdd(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vti16_vti16")]
        public static extern Vector<short> UnzipOdd(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vtu32_vtu32")]
        public static extern Vector<uint> UnzipOdd(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vtu64_vtu64")]
        public static extern Vector<ulong> UnzipOdd(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_UnzipOdd_vtu16_vtu16")]
        public static extern Vector<ushort> UnzipOdd(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vtu8_vtu8")]
        public static extern Vector<byte> VectorTableLookup(Vector<byte> data, Vector<byte> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vtf64_vtu64")]
        public static extern Vector<double> VectorTableLookup(Vector<double> data, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vtf32_vtu32")]
        public static extern Vector<float> VectorTableLookup(Vector<float> data, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vti32_vtu32")]
        public static extern Vector<int> VectorTableLookup(Vector<int> data, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vti64_vtu64")]
        public static extern Vector<long> VectorTableLookup(Vector<long> data, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vti8_vtu8")]
        public static extern Vector<sbyte> VectorTableLookup(Vector<sbyte> data, Vector<byte> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vti16_vtu16")]
        public static extern Vector<short> VectorTableLookup(Vector<short> data, Vector<ushort> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vtu32_vtu32")]
        public static extern Vector<uint> VectorTableLookup(Vector<uint> data, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vtu64_vtu64")]
        public static extern Vector<ulong> VectorTableLookup(Vector<ulong> data, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve_VectorTableLookup_vtu16_vtu16")]
        public static extern Vector<ushort> VectorTableLookup(Vector<ushort> data, Vector<ushort> indices);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtend16_vtu32")]
        public static extern Vector<uint> ZeroExtend16(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtend16_vtu64")]
        public static extern Vector<ulong> ZeroExtend16(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtend32_vtu64")]
        public static extern Vector<ulong> ZeroExtend32(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtend8_vtu32")]
        public static extern Vector<uint> ZeroExtend8(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtend8_vtu64")]
        public static extern Vector<ulong> ZeroExtend8(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtend8_vtu16")]
        public static extern Vector<ushort> ZeroExtend8(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtendWideningLower_vtu8")]
        public static extern Vector<ushort> ZeroExtendWideningLower(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtendWideningLower_vtu32")]
        public static extern Vector<ulong> ZeroExtendWideningLower(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtendWideningLower_vtu16")]
        public static extern Vector<uint> ZeroExtendWideningLower(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtendWideningUpper_vtu8")]
        public static extern Vector<ushort> ZeroExtendWideningUpper(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtendWideningUpper_vtu32")]
        public static extern Vector<ulong> ZeroExtendWideningUpper(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_ZeroExtendWideningUpper_vtu16")]
        public static extern Vector<uint> ZeroExtendWideningUpper(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vtu8_vtu8")]
        public static extern Vector<byte> ZipHigh(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vtf64_vtf64")]
        public static extern Vector<double> ZipHigh(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vtf32_vtf32")]
        public static extern Vector<float> ZipHigh(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vti32_vti32")]
        public static extern Vector<int> ZipHigh(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vti64_vti64")]
        public static extern Vector<long> ZipHigh(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vti8_vti8")]
        public static extern Vector<sbyte> ZipHigh(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vti16_vti16")]
        public static extern Vector<short> ZipHigh(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vtu32_vtu32")]
        public static extern Vector<uint> ZipHigh(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vtu64_vtu64")]
        public static extern Vector<ulong> ZipHigh(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ZipHigh_vtu16_vtu16")]
        public static extern Vector<ushort> ZipHigh(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vtu8_vtu8")]
        public static extern Vector<byte> ZipLow(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vtf64_vtf64")]
        public static extern Vector<double> ZipLow(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vtf32_vtf32")]
        public static extern Vector<float> ZipLow(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vti32_vti32")]
        public static extern Vector<int> ZipLow(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vti64_vti64")]
        public static extern Vector<long> ZipLow(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vti8_vti8")]
        public static extern Vector<sbyte> ZipLow(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vti16_vti16")]
        public static extern Vector<short> ZipLow(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vtu32_vtu32")]
        public static extern Vector<uint> ZipLow(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vtu64_vtu64")]
        public static extern Vector<ulong> ZipLow(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ZipLow_vtu16_vtu16")]
        public static extern Vector<ushort> ZipLow(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Abs_vti8")]
        public static extern Vector<sbyte> Abs(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_Abs_vti16")]
        public static extern Vector<short> Abs(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_Abs_vti32")]
        public static extern Vector<int> Abs(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_Abs_vti64")]
        public static extern Vector<long> Abs(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_Abs_vtf32")]
        public static extern Vector<float> Abs(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_Abs_vtf64")]
        public static extern Vector<double> Abs(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vti8_vti8")]
        public static extern Vector<sbyte> AbsoluteDifference(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vtu8_vtu8")]
        public static extern Vector<byte> AbsoluteDifference(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vti16_vti16")]
        public static extern Vector<short> AbsoluteDifference(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vtu16_vtu16")]
        public static extern Vector<ushort> AbsoluteDifference(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vti32_vti32")]
        public static extern Vector<int> AbsoluteDifference(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vtu32_vtu32")]
        public static extern Vector<uint> AbsoluteDifference(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vti64_vti64")]
        public static extern Vector<long> AbsoluteDifference(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vtu64_vtu64")]
        public static extern Vector<ulong> AbsoluteDifference(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vtf32_vtf32")]
        public static extern Vector<float> AbsoluteDifference(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_AbsoluteDifference_vtf64_vtf64")]
        public static extern Vector<double> AbsoluteDifference(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vti8_vti8")]
        public static extern Vector<sbyte> Add(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vtu8_vtu8")]
        public static extern Vector<byte> Add(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vti16_vti16")]
        public static extern Vector<short> Add(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vtu16_vtu16")]
        public static extern Vector<ushort> Add(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vti32_vti32")]
        public static extern Vector<int> Add(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vtu32_vtu32")]
        public static extern Vector<uint> Add(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vti64_vti64")]
        public static extern Vector<long> Add(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vtu64_vtu64")]
        public static extern Vector<ulong> Add(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vtf32_vtf32")]
        public static extern Vector<float> Add(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_Add_vtf64_vtf64")]
        public static extern Vector<double> Add(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vti8_vti8")]
        public static extern Vector<sbyte> AddSaturate(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vtu8_vtu8")]
        public static extern Vector<byte> AddSaturate(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vti16_vti16")]
        public static extern Vector<short> AddSaturate(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vtu16_vtu16")]
        public static extern Vector<ushort> AddSaturate(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vti32_vti32")]
        public static extern Vector<int> AddSaturate(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vtu32_vtu32")]
        public static extern Vector<uint> AddSaturate(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vti64_vti64")]
        public static extern Vector<long> AddSaturate(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_AddSaturate_vtu64_vtu64")]
        public static extern Vector<ulong> AddSaturate(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Divide_vtf32_vtf32")]
        public static extern Vector<float> Divide(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_Divide_vtf64_vtf64")]
        public static extern Vector<double> Divide(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplyAdd_vtf32_vtf32_vtf32")]
        public static extern Vector<float> FusedMultiplyAdd(Vector<float> addend, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplyAdd_vtf64_vtf64_vtf64")]
        public static extern Vector<double> FusedMultiplyAdd(Vector<double> addend, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplySubtract_vtf32_vtf32_vtf32")]
        public static extern Vector<float> FusedMultiplySubtract(Vector<float> minuend, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplySubtract_vtf64_vtf64_vtf64")]
        public static extern Vector<double> FusedMultiplySubtract(Vector<double> minuend, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vti8_vti8")]
        public static extern Vector<sbyte> Max(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vtu8_vtu8")]
        public static extern Vector<byte> Max(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vti16_vti16")]
        public static extern Vector<short> Max(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vtu16_vtu16")]
        public static extern Vector<ushort> Max(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vti32_vti32")]
        public static extern Vector<int> Max(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vtu32_vtu32")]
        public static extern Vector<uint> Max(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vti64_vti64")]
        public static extern Vector<long> Max(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vtu64_vtu64")]
        public static extern Vector<ulong> Max(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vtf32_vtf32")]
        public static extern Vector<float> Max(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_Max_vtf64_vtf64")]
        public static extern Vector<double> Max(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_MaxNumber_vtf32_vtf32")]
        public static extern Vector<float> MaxNumber(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_MaxNumber_vtf64_vtf64")]
        public static extern Vector<double> MaxNumber(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vti8_vti8")]
        public static extern Vector<sbyte> Min(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vtu8_vtu8")]
        public static extern Vector<byte> Min(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vti16_vti16")]
        public static extern Vector<short> Min(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vtu16_vtu16")]
        public static extern Vector<ushort> Min(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vti32_vti32")]
        public static extern Vector<int> Min(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vtu32_vtu32")]
        public static extern Vector<uint> Min(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vti64_vti64")]
        public static extern Vector<long> Min(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vtu64_vtu64")]
        public static extern Vector<ulong> Min(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vtf32_vtf32")]
        public static extern Vector<float> Min(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_Min_vtf64_vtf64")]
        public static extern Vector<double> Min(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_MinNumber_vtf32_vtf32")]
        public static extern Vector<float> MinNumber(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_MinNumber_vtf64_vtf64")]
        public static extern Vector<double> MinNumber(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vti8_vti8")]
        public static extern Vector<sbyte> Multiply(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vtu8_vtu8")]
        public static extern Vector<byte> Multiply(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vti16_vti16")]
        public static extern Vector<short> Multiply(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vtu16_vtu16")]
        public static extern Vector<ushort> Multiply(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vti32_vti32")]
        public static extern Vector<int> Multiply(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vtu32_vtu32")]
        public static extern Vector<uint> Multiply(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vti64_vti64")]
        public static extern Vector<long> Multiply(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vtu64_vtu64")]
        public static extern Vector<ulong> Multiply(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vtf32_vtf32")]
        public static extern Vector<float> Multiply(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_Multiply_vtf64_vtf64")]
        public static extern Vector<double> Multiply(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vti8_vti8_vti8")]
        public static extern Vector<sbyte> MultiplyAdd(Vector<sbyte> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> MultiplyAdd(Vector<byte> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vti16_vti16_vti16")]
        public static extern Vector<short> MultiplyAdd(Vector<short> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> MultiplyAdd(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vti32_vti32_vti32")]
        public static extern Vector<int> MultiplyAdd(Vector<int> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> MultiplyAdd(Vector<uint> addend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vti64_vti64_vti64")]
        public static extern Vector<long> MultiplyAdd(Vector<long> addend, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAdd_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> MultiplyAdd(Vector<ulong> addend, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vti8_vti8_vti8")]
        public static extern Vector<sbyte> MultiplySubtract(Vector<sbyte> minuend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> MultiplySubtract(Vector<byte> minuend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vti16_vti16_vti16")]
        public static extern Vector<short> MultiplySubtract(Vector<short> minuend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> MultiplySubtract(Vector<ushort> minuend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vti32_vti32_vti32")]
        public static extern Vector<int> MultiplySubtract(Vector<int> minuend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> MultiplySubtract(Vector<uint> minuend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vti64_vti64_vti64")]
        public static extern Vector<long> MultiplySubtract(Vector<long> minuend, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_MultiplySubtract_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> MultiplySubtract(Vector<ulong> minuend, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Negate_vti8")]
        public static extern Vector<sbyte> Negate(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_Negate_vti16")]
        public static extern Vector<short> Negate(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_Negate_vti32")]
        public static extern Vector<int> Negate(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_Negate_vti64")]
        public static extern Vector<long> Negate(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_Negate_vtf32")]
        public static extern Vector<float> Negate(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_Negate_vtf64")]
        public static extern Vector<double> Negate(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_Sqrt_vtf32")]
        public static extern Vector<float> Sqrt(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_Sqrt_vtf64")]
        public static extern Vector<double> Sqrt(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vti8_vti8")]
        public static extern Vector<sbyte> Subtract(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vtu8_vtu8")]
        public static extern Vector<byte> Subtract(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vti16_vti16")]
        public static extern Vector<short> Subtract(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vtu16_vtu16")]
        public static extern Vector<ushort> Subtract(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vti32_vti32")]
        public static extern Vector<int> Subtract(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vtu32_vtu32")]
        public static extern Vector<uint> Subtract(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vti64_vti64")]
        public static extern Vector<long> Subtract(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vtu64_vtu64")]
        public static extern Vector<ulong> Subtract(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vtf32_vtf32")]
        public static extern Vector<float> Subtract(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_Subtract_vtf64_vtf64")]
        public static extern Vector<double> Subtract(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vti8_vti8")]
        public static extern Vector<sbyte> SubtractSaturate(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vtu8_vtu8")]
        public static extern Vector<byte> SubtractSaturate(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vti16_vti16")]
        public static extern Vector<short> SubtractSaturate(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vtu16_vtu16")]
        public static extern Vector<ushort> SubtractSaturate(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vti32_vti32")]
        public static extern Vector<int> SubtractSaturate(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vtu32_vtu32")]
        public static extern Vector<uint> SubtractSaturate(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vti64_vti64")]
        public static extern Vector<long> SubtractSaturate(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_SubtractSaturate_vtu64_vtu64")]
        public static extern Vector<ulong> SubtractSaturate(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_And_vti8_vti8")]
        public static extern Vector<sbyte> And(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_And_vtu8_vtu8")]
        public static extern Vector<byte> And(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_And_vti16_vti16")]
        public static extern Vector<short> And(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_And_vtu16_vtu16")]
        public static extern Vector<ushort> And(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_And_vti32_vti32")]
        public static extern Vector<int> And(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_And_vtu32_vtu32")]
        public static extern Vector<uint> And(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_And_vti64_vti64")]
        public static extern Vector<long> And(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_And_vtu64_vtu64")]
        public static extern Vector<ulong> And(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vti8_vti8")]
        public static extern Vector<sbyte> BitwiseClear(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vtu8_vtu8")]
        public static extern Vector<byte> BitwiseClear(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vti16_vti16")]
        public static extern Vector<short> BitwiseClear(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vtu16_vtu16")]
        public static extern Vector<ushort> BitwiseClear(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vti32_vti32")]
        public static extern Vector<int> BitwiseClear(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vtu32_vtu32")]
        public static extern Vector<uint> BitwiseClear(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vti64_vti64")]
        public static extern Vector<long> BitwiseClear(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_BitwiseClear_vtu64_vtu64")]
        public static extern Vector<ulong> BitwiseClear(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Not_vti8")]
        public static extern Vector<sbyte> Not(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_Not_vtu8")]
        public static extern Vector<byte> Not(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_Not_vti16")]
        public static extern Vector<short> Not(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_Not_vtu16")]
        public static extern Vector<ushort> Not(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_Not_vti32")]
        public static extern Vector<int> Not(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_Not_vtu32")]
        public static extern Vector<uint> Not(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_Not_vti64")]
        public static extern Vector<long> Not(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_Not_vtu64")]
        public static extern Vector<ulong> Not(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_Or_vti8_vti8")]
        public static extern Vector<sbyte> Or(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Or_vtu8_vtu8")]
        public static extern Vector<byte> Or(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Or_vti16_vti16")]
        public static extern Vector<short> Or(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Or_vtu16_vtu16")]
        public static extern Vector<ushort> Or(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Or_vti32_vti32")]
        public static extern Vector<int> Or(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Or_vtu32_vtu32")]
        public static extern Vector<uint> Or(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Or_vti64_vti64")]
        public static extern Vector<long> Or(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Or_vtu64_vtu64")]
        public static extern Vector<ulong> Or(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vti8_vti8")]
        public static extern Vector<sbyte> Xor(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vtu8_vtu8")]
        public static extern Vector<byte> Xor(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vti16_vti16")]
        public static extern Vector<short> Xor(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vtu16_vtu16")]
        public static extern Vector<ushort> Xor(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vti32_vti32")]
        public static extern Vector<int> Xor(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vtu32_vtu32")]
        public static extern Vector<uint> Xor(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vti64_vti64")]
        public static extern Vector<long> Xor(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_Xor_vtu64_vtu64")]
        public static extern Vector<ulong> Xor(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vti8_vtu8")]
        public static extern Vector<sbyte> ShiftLeftLogical(Vector<sbyte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vtu8_vtu8")]
        public static extern Vector<byte> ShiftLeftLogical(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vti16_vtu16")]
        public static extern Vector<short> ShiftLeftLogical(Vector<short> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vtu16_vtu16")]
        public static extern Vector<ushort> ShiftLeftLogical(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vti32_vtu32")]
        public static extern Vector<int> ShiftLeftLogical(Vector<int> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vtu32_vtu32")]
        public static extern Vector<uint> ShiftLeftLogical(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vti64_vtu64")]
        public static extern Vector<long> ShiftLeftLogical(Vector<long> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vtu64_vtu64")]
        public static extern Vector<ulong> ShiftLeftLogical(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vti8_vtu64")]
        public static extern Vector<sbyte> ShiftLeftLogical(Vector<sbyte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vtu8_vtu64")]
        public static extern Vector<byte> ShiftLeftLogical(Vector<byte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vti16_vtu64")]
        public static extern Vector<short> ShiftLeftLogical(Vector<short> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vtu16_vtu64")]
        public static extern Vector<ushort> ShiftLeftLogical(Vector<ushort> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vti32_vtu64")]
        public static extern Vector<int> ShiftLeftLogical(Vector<int> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftLeftLogical_vtu32_vtu64")]
        public static extern Vector<uint> ShiftLeftLogical(Vector<uint> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmetic_vti8_vtu8")]
        public static extern Vector<sbyte> ShiftRightArithmetic(Vector<sbyte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmetic_vti16_vtu16")]
        public static extern Vector<short> ShiftRightArithmetic(Vector<short> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmetic_vti32_vtu32")]
        public static extern Vector<int> ShiftRightArithmetic(Vector<int> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmetic_vti64_vtu64")]
        public static extern Vector<long> ShiftRightArithmetic(Vector<long> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmetic_vti8_vtu64")]
        public static extern Vector<sbyte> ShiftRightArithmetic(Vector<sbyte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmetic_vti16_vtu64")]
        public static extern Vector<short> ShiftRightArithmetic(Vector<short> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmetic_vti32_vtu64")]
        public static extern Vector<int> ShiftRightArithmetic(Vector<int> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightLogical_vtu8_vtu8")]
        public static extern Vector<byte> ShiftRightLogical(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightLogical_vtu16_vtu16")]
        public static extern Vector<ushort> ShiftRightLogical(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightLogical_vtu32_vtu32")]
        public static extern Vector<uint> ShiftRightLogical(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightLogical_vtu64_vtu64")]
        public static extern Vector<ulong> ShiftRightLogical(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightLogical_vtu8_vtu64")]
        public static extern Vector<byte> ShiftRightLogical(Vector<byte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightLogical_vtu16_vtu64")]
        public static extern Vector<ushort> ShiftRightLogical(Vector<ushort> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightLogical_vtu32_vtu64")]
        public static extern Vector<uint> ShiftRightLogical(Vector<uint> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vti8_vti8")]
        public static extern Vector<sbyte> CompareEqual(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vtu8_vtu8")]
        public static extern Vector<byte> CompareEqual(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vti16_vti16")]
        public static extern Vector<short> CompareEqual(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vtu16_vtu16")]
        public static extern Vector<ushort> CompareEqual(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vti32_vti32")]
        public static extern Vector<int> CompareEqual(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vtu32_vtu32")]
        public static extern Vector<uint> CompareEqual(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vti64_vti64")]
        public static extern Vector<long> CompareEqual(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vtu64_vtu64")]
        public static extern Vector<ulong> CompareEqual(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vtf32_vtf32")]
        public static extern Vector<float> CompareEqual(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vtf64_vtf64")]
        public static extern Vector<double> CompareEqual(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vti8_vti64")]
        public static extern Vector<sbyte> CompareEqual(Vector<sbyte> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vti16_vti64")]
        public static extern Vector<short> CompareEqual(Vector<short> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareEqual_vti32_vti64")]
        public static extern Vector<int> CompareEqual(Vector<int> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vti8_vti8")]
        public static extern Vector<sbyte> CompareGreaterThan(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtu8_vtu8")]
        public static extern Vector<byte> CompareGreaterThan(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vti16_vti16")]
        public static extern Vector<short> CompareGreaterThan(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtu16_vtu16")]
        public static extern Vector<ushort> CompareGreaterThan(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vti32_vti32")]
        public static extern Vector<int> CompareGreaterThan(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtu32_vtu32")]
        public static extern Vector<uint> CompareGreaterThan(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vti64_vti64")]
        public static extern Vector<long> CompareGreaterThan(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtu64_vtu64")]
        public static extern Vector<ulong> CompareGreaterThan(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtf32_vtf32")]
        public static extern Vector<float> CompareGreaterThan(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtf64_vtf64")]
        public static extern Vector<double> CompareGreaterThan(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vti8_vti64")]
        public static extern Vector<sbyte> CompareGreaterThan(Vector<sbyte> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtu8_vtu64")]
        public static extern Vector<byte> CompareGreaterThan(Vector<byte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vti16_vti64")]
        public static extern Vector<short> CompareGreaterThan(Vector<short> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtu16_vtu64")]
        public static extern Vector<ushort> CompareGreaterThan(Vector<ushort> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vti32_vti64")]
        public static extern Vector<int> CompareGreaterThan(Vector<int> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThan_vtu32_vtu64")]
        public static extern Vector<uint> CompareGreaterThan(Vector<uint> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vti8_vti8")]
        public static extern Vector<sbyte> CompareGreaterThanOrEqual(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtu8_vtu8")]
        public static extern Vector<byte> CompareGreaterThanOrEqual(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vti16_vti16")]
        public static extern Vector<short> CompareGreaterThanOrEqual(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtu16_vtu16")]
        public static extern Vector<ushort> CompareGreaterThanOrEqual(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vti32_vti32")]
        public static extern Vector<int> CompareGreaterThanOrEqual(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtu32_vtu32")]
        public static extern Vector<uint> CompareGreaterThanOrEqual(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vti64_vti64")]
        public static extern Vector<long> CompareGreaterThanOrEqual(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtu64_vtu64")]
        public static extern Vector<ulong> CompareGreaterThanOrEqual(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtf32_vtf32")]
        public static extern Vector<float> CompareGreaterThanOrEqual(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtf64_vtf64")]
        public static extern Vector<double> CompareGreaterThanOrEqual(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vti8_vti64")]
        public static extern Vector<sbyte> CompareGreaterThanOrEqual(Vector<sbyte> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtu8_vtu64")]
        public static extern Vector<byte> CompareGreaterThanOrEqual(Vector<byte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vti16_vti64")]
        public static extern Vector<short> CompareGreaterThanOrEqual(Vector<short> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtu16_vtu64")]
        public static extern Vector<ushort> CompareGreaterThanOrEqual(Vector<ushort> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vti32_vti64")]
        public static extern Vector<int> CompareGreaterThanOrEqual(Vector<int> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareGreaterThanOrEqual_vtu32_vtu64")]
        public static extern Vector<uint> CompareGreaterThanOrEqual(Vector<uint> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vti8_vti8")]
        public static extern Vector<sbyte> CompareLessThan(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtu8_vtu8")]
        public static extern Vector<byte> CompareLessThan(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vti16_vti16")]
        public static extern Vector<short> CompareLessThan(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtu16_vtu16")]
        public static extern Vector<ushort> CompareLessThan(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vti32_vti32")]
        public static extern Vector<int> CompareLessThan(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtu32_vtu32")]
        public static extern Vector<uint> CompareLessThan(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vti64_vti64")]
        public static extern Vector<long> CompareLessThan(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtu64_vtu64")]
        public static extern Vector<ulong> CompareLessThan(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtf32_vtf32")]
        public static extern Vector<float> CompareLessThan(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtf64_vtf64")]
        public static extern Vector<double> CompareLessThan(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vti8_vti64")]
        public static extern Vector<sbyte> CompareLessThan(Vector<sbyte> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtu8_vtu64")]
        public static extern Vector<byte> CompareLessThan(Vector<byte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vti16_vti64")]
        public static extern Vector<short> CompareLessThan(Vector<short> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtu16_vtu64")]
        public static extern Vector<ushort> CompareLessThan(Vector<ushort> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vti32_vti64")]
        public static extern Vector<int> CompareLessThan(Vector<int> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThan_vtu32_vtu64")]
        public static extern Vector<uint> CompareLessThan(Vector<uint> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vti8_vti8")]
        public static extern Vector<sbyte> CompareLessThanOrEqual(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtu8_vtu8")]
        public static extern Vector<byte> CompareLessThanOrEqual(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vti16_vti16")]
        public static extern Vector<short> CompareLessThanOrEqual(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtu16_vtu16")]
        public static extern Vector<ushort> CompareLessThanOrEqual(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vti32_vti32")]
        public static extern Vector<int> CompareLessThanOrEqual(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtu32_vtu32")]
        public static extern Vector<uint> CompareLessThanOrEqual(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vti64_vti64")]
        public static extern Vector<long> CompareLessThanOrEqual(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtu64_vtu64")]
        public static extern Vector<ulong> CompareLessThanOrEqual(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtf32_vtf32")]
        public static extern Vector<float> CompareLessThanOrEqual(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtf64_vtf64")]
        public static extern Vector<double> CompareLessThanOrEqual(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vti8_vti64")]
        public static extern Vector<sbyte> CompareLessThanOrEqual(Vector<sbyte> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtu8_vtu64")]
        public static extern Vector<byte> CompareLessThanOrEqual(Vector<byte> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vti16_vti64")]
        public static extern Vector<short> CompareLessThanOrEqual(Vector<short> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtu16_vtu64")]
        public static extern Vector<ushort> CompareLessThanOrEqual(Vector<ushort> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vti32_vti64")]
        public static extern Vector<int> CompareLessThanOrEqual(Vector<int> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareLessThanOrEqual_vtu32_vtu64")]
        public static extern Vector<uint> CompareLessThanOrEqual(Vector<uint> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vti8_vti8")]
        public static extern Vector<sbyte> CompareNotEqualTo(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vtu8_vtu8")]
        public static extern Vector<byte> CompareNotEqualTo(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vti16_vti16")]
        public static extern Vector<short> CompareNotEqualTo(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vtu16_vtu16")]
        public static extern Vector<ushort> CompareNotEqualTo(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vti32_vti32")]
        public static extern Vector<int> CompareNotEqualTo(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vtu32_vtu32")]
        public static extern Vector<uint> CompareNotEqualTo(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vti64_vti64")]
        public static extern Vector<long> CompareNotEqualTo(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vtu64_vtu64")]
        public static extern Vector<ulong> CompareNotEqualTo(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vtf32_vtf32")]
        public static extern Vector<float> CompareNotEqualTo(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vtf64_vtf64")]
        public static extern Vector<double> CompareNotEqualTo(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vti8_vti64")]
        public static extern Vector<sbyte> CompareNotEqualTo(Vector<sbyte> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vti16_vti64")]
        public static extern Vector<short> CompareNotEqualTo(Vector<short> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareNotEqualTo_vti32_vti64")]
        public static extern Vector<int> CompareNotEqualTo(Vector<int> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_CompareUnordered_vtf32_vtf32")]
        public static extern Vector<float> CompareUnordered(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_CompareUnordered_vtf64_vtf64")]
        public static extern Vector<double> CompareUnordered(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSByte_i32_i32")]
        public static extern Vector<sbyte> CreateWhileLessThanMaskSByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSByte_u32_u32")]
        public static extern Vector<sbyte> CreateWhileLessThanMaskSByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSByte_i64_i64")]
        public static extern Vector<sbyte> CreateWhileLessThanMaskSByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSByte_u64_u64")]
        public static extern Vector<sbyte> CreateWhileLessThanMaskSByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskByte_i32_i32")]
        public static extern Vector<byte> CreateWhileLessThanMaskByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskByte_u32_u32")]
        public static extern Vector<byte> CreateWhileLessThanMaskByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskByte_i64_i64")]
        public static extern Vector<byte> CreateWhileLessThanMaskByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskByte_u64_u64")]
        public static extern Vector<byte> CreateWhileLessThanMaskByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt16_i32_i32")]
        public static extern Vector<short> CreateWhileLessThanMaskInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt16_u32_u32")]
        public static extern Vector<short> CreateWhileLessThanMaskInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt16_i64_i64")]
        public static extern Vector<short> CreateWhileLessThanMaskInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt16_u64_u64")]
        public static extern Vector<short> CreateWhileLessThanMaskInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt16_i32_i32")]
        public static extern Vector<ushort> CreateWhileLessThanMaskUInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt16_u32_u32")]
        public static extern Vector<ushort> CreateWhileLessThanMaskUInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt16_i64_i64")]
        public static extern Vector<ushort> CreateWhileLessThanMaskUInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt16_u64_u64")]
        public static extern Vector<ushort> CreateWhileLessThanMaskUInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt32_i32_i32")]
        public static extern Vector<int> CreateWhileLessThanMaskInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt32_u32_u32")]
        public static extern Vector<int> CreateWhileLessThanMaskInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt32_i64_i64")]
        public static extern Vector<int> CreateWhileLessThanMaskInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt32_u64_u64")]
        public static extern Vector<int> CreateWhileLessThanMaskInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt32_i32_i32")]
        public static extern Vector<uint> CreateWhileLessThanMaskUInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt32_u32_u32")]
        public static extern Vector<uint> CreateWhileLessThanMaskUInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt32_i64_i64")]
        public static extern Vector<uint> CreateWhileLessThanMaskUInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt32_u64_u64")]
        public static extern Vector<uint> CreateWhileLessThanMaskUInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt64_i32_i32")]
        public static extern Vector<long> CreateWhileLessThanMaskInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt64_u32_u32")]
        public static extern Vector<long> CreateWhileLessThanMaskInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt64_i64_i64")]
        public static extern Vector<long> CreateWhileLessThanMaskInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskInt64_u64_u64")]
        public static extern Vector<long> CreateWhileLessThanMaskInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt64_i32_i32")]
        public static extern Vector<ulong> CreateWhileLessThanMaskUInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt64_u32_u32")]
        public static extern Vector<ulong> CreateWhileLessThanMaskUInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt64_i64_i64")]
        public static extern Vector<ulong> CreateWhileLessThanMaskUInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskUInt64_u64_u64")]
        public static extern Vector<ulong> CreateWhileLessThanMaskUInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSingle_i32_i32")]
        public static extern Vector<float> CreateWhileLessThanMaskSingle(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSingle_u32_u32")]
        public static extern Vector<float> CreateWhileLessThanMaskSingle(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSingle_i64_i64")]
        public static extern Vector<float> CreateWhileLessThanMaskSingle(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskSingle_u64_u64")]
        public static extern Vector<float> CreateWhileLessThanMaskSingle(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskDouble_i32_i32")]
        public static extern Vector<double> CreateWhileLessThanMaskDouble(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskDouble_u32_u32")]
        public static extern Vector<double> CreateWhileLessThanMaskDouble(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskDouble_i64_i64")]
        public static extern Vector<double> CreateWhileLessThanMaskDouble(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanMaskDouble_u64_u64")]
        public static extern Vector<double> CreateWhileLessThanMaskDouble(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSByte_i32_i32")]
        public static extern Vector<sbyte> CreateWhileLessThanOrEqualMaskSByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSByte_u32_u32")]
        public static extern Vector<sbyte> CreateWhileLessThanOrEqualMaskSByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSByte_i64_i64")]
        public static extern Vector<sbyte> CreateWhileLessThanOrEqualMaskSByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSByte_u64_u64")]
        public static extern Vector<sbyte> CreateWhileLessThanOrEqualMaskSByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskByte_i32_i32")]
        public static extern Vector<byte> CreateWhileLessThanOrEqualMaskByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskByte_u32_u32")]
        public static extern Vector<byte> CreateWhileLessThanOrEqualMaskByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskByte_i64_i64")]
        public static extern Vector<byte> CreateWhileLessThanOrEqualMaskByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskByte_u64_u64")]
        public static extern Vector<byte> CreateWhileLessThanOrEqualMaskByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt16_i32_i32")]
        public static extern Vector<short> CreateWhileLessThanOrEqualMaskInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt16_u32_u32")]
        public static extern Vector<short> CreateWhileLessThanOrEqualMaskInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt16_i64_i64")]
        public static extern Vector<short> CreateWhileLessThanOrEqualMaskInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt16_u64_u64")]
        public static extern Vector<short> CreateWhileLessThanOrEqualMaskInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt16_i32_i32")]
        public static extern Vector<ushort> CreateWhileLessThanOrEqualMaskUInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt16_u32_u32")]
        public static extern Vector<ushort> CreateWhileLessThanOrEqualMaskUInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt16_i64_i64")]
        public static extern Vector<ushort> CreateWhileLessThanOrEqualMaskUInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt16_u64_u64")]
        public static extern Vector<ushort> CreateWhileLessThanOrEqualMaskUInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt32_i32_i32")]
        public static extern Vector<int> CreateWhileLessThanOrEqualMaskInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt32_u32_u32")]
        public static extern Vector<int> CreateWhileLessThanOrEqualMaskInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt32_i64_i64")]
        public static extern Vector<int> CreateWhileLessThanOrEqualMaskInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt32_u64_u64")]
        public static extern Vector<int> CreateWhileLessThanOrEqualMaskInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt32_i32_i32")]
        public static extern Vector<uint> CreateWhileLessThanOrEqualMaskUInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt32_u32_u32")]
        public static extern Vector<uint> CreateWhileLessThanOrEqualMaskUInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt32_i64_i64")]
        public static extern Vector<uint> CreateWhileLessThanOrEqualMaskUInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt32_u64_u64")]
        public static extern Vector<uint> CreateWhileLessThanOrEqualMaskUInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt64_i32_i32")]
        public static extern Vector<long> CreateWhileLessThanOrEqualMaskInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt64_u32_u32")]
        public static extern Vector<long> CreateWhileLessThanOrEqualMaskInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt64_i64_i64")]
        public static extern Vector<long> CreateWhileLessThanOrEqualMaskInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskInt64_u64_u64")]
        public static extern Vector<long> CreateWhileLessThanOrEqualMaskInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt64_i32_i32")]
        public static extern Vector<ulong> CreateWhileLessThanOrEqualMaskUInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt64_u32_u32")]
        public static extern Vector<ulong> CreateWhileLessThanOrEqualMaskUInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt64_i64_i64")]
        public static extern Vector<ulong> CreateWhileLessThanOrEqualMaskUInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskUInt64_u64_u64")]
        public static extern Vector<ulong> CreateWhileLessThanOrEqualMaskUInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSingle_i32_i32")]
        public static extern Vector<float> CreateWhileLessThanOrEqualMaskSingle(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSingle_u32_u32")]
        public static extern Vector<float> CreateWhileLessThanOrEqualMaskSingle(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSingle_i64_i64")]
        public static extern Vector<float> CreateWhileLessThanOrEqualMaskSingle(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskSingle_u64_u64")]
        public static extern Vector<float> CreateWhileLessThanOrEqualMaskSingle(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskDouble_i32_i32")]
        public static extern Vector<double> CreateWhileLessThanOrEqualMaskDouble(int left, int right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskDouble_u32_u32")]
        public static extern Vector<double> CreateWhileLessThanOrEqualMaskDouble(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskDouble_i64_i64")]
        public static extern Vector<double> CreateWhileLessThanOrEqualMaskDouble(long left, long right);

        [CS2X.Native("cs2x_arm_Sve_CreateWhileLessThanOrEqualMaskDouble_u64_u64")]
        public static extern Vector<double> CreateWhileLessThanOrEqualMaskDouble(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vti8_vti8_vti8")]
        public static extern Vector<sbyte> ConditionalSelect(Vector<sbyte> mask, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> ConditionalSelect(Vector<byte> mask, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vti16_vti16_vti16")]
        public static extern Vector<short> ConditionalSelect(Vector<short> mask, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> ConditionalSelect(Vector<ushort> mask, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vti32_vti32_vti32")]
        public static extern Vector<int> ConditionalSelect(Vector<int> mask, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> ConditionalSelect(Vector<uint> mask, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vti64_vti64_vti64")]
        public static extern Vector<long> ConditionalSelect(Vector<long> mask, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> ConditionalSelect(Vector<ulong> mask, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vtf32_vtf32_vtf32")]
        public static extern Vector<float> ConditionalSelect(Vector<float> mask, Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve_ConditionalSelect_vtf64_vtf64_vtf64")]
        public static extern Vector<double> ConditionalSelect(Vector<double> mask, Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve_Compact_vti32_vti32")]
        public static extern Vector<int> Compact(Vector<int> mask, Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_Compact_vtu32_vtu32")]
        public static extern Vector<uint> Compact(Vector<uint> mask, Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_Compact_vti64_vti64")]
        public static extern Vector<long> Compact(Vector<long> mask, Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_Compact_vtu64_vtu64")]
        public static extern Vector<ulong> Compact(Vector<ulong> mask, Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_Compact_vtf32_vtf32")]
        public static extern Vector<float> Compact(Vector<float> mask, Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_Compact_vtf64_vtf64")]
        public static extern Vector<double> Compact(Vector<double> mask, Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vti8_vti8")]
        public static extern ulong GetActiveElementCount(Vector<sbyte> mask, Vector<sbyte> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vtu8_vtu8")]
        public static extern ulong GetActiveElementCount(Vector<byte> mask, Vector<byte> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vti16_vti16")]
        public static extern ulong GetActiveElementCount(Vector<short> mask, Vector<short> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vtu16_vtu16")]
        public static extern ulong GetActiveElementCount(Vector<ushort> mask, Vector<ushort> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vti32_vti32")]
        public static extern ulong GetActiveElementCount(Vector<int> mask, Vector<int> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vtu32_vtu32")]
        public static extern ulong GetActiveElementCount(Vector<uint> mask, Vector<uint> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vti64_vti64")]
        public static extern ulong GetActiveElementCount(Vector<long> mask, Vector<long> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vtu64_vtu64")]
        public static extern ulong GetActiveElementCount(Vector<ulong> mask, Vector<ulong> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vtf32_vtf32")]
        public static extern ulong GetActiveElementCount(Vector<float> mask, Vector<float> from);

        [CS2X.Native("cs2x_arm_Sve_GetActiveElementCount_vtf64_vtf64")]
        public static extern ulong GetActiveElementCount(Vector<double> mask, Vector<double> from);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vti8_vti8")]
        public static extern bool TestAnyTrue(Vector<sbyte> mask, Vector<sbyte> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vtu8_vtu8")]
        public static extern bool TestAnyTrue(Vector<byte> mask, Vector<byte> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vti16_vti16")]
        public static extern bool TestAnyTrue(Vector<short> mask, Vector<short> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vtu16_vtu16")]
        public static extern bool TestAnyTrue(Vector<ushort> mask, Vector<ushort> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vti32_vti32")]
        public static extern bool TestAnyTrue(Vector<int> mask, Vector<int> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vtu32_vtu32")]
        public static extern bool TestAnyTrue(Vector<uint> mask, Vector<uint> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vti64_vti64")]
        public static extern bool TestAnyTrue(Vector<long> mask, Vector<long> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vtu64_vtu64")]
        public static extern bool TestAnyTrue(Vector<ulong> mask, Vector<ulong> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vtf32_vtf32")]
        public static extern bool TestAnyTrue(Vector<float> mask, Vector<float> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestAnyTrue_vtf64_vtf64")]
        public static extern bool TestAnyTrue(Vector<double> mask, Vector<double> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vti8_vti8")]
        public static extern bool TestFirstTrue(Vector<sbyte> leftMask, Vector<sbyte> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vtu8_vtu8")]
        public static extern bool TestFirstTrue(Vector<byte> leftMask, Vector<byte> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vti16_vti16")]
        public static extern bool TestFirstTrue(Vector<short> leftMask, Vector<short> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vtu16_vtu16")]
        public static extern bool TestFirstTrue(Vector<ushort> leftMask, Vector<ushort> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vti32_vti32")]
        public static extern bool TestFirstTrue(Vector<int> leftMask, Vector<int> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vtu32_vtu32")]
        public static extern bool TestFirstTrue(Vector<uint> leftMask, Vector<uint> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vti64_vti64")]
        public static extern bool TestFirstTrue(Vector<long> leftMask, Vector<long> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vtu64_vtu64")]
        public static extern bool TestFirstTrue(Vector<ulong> leftMask, Vector<ulong> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vtf32_vtf32")]
        public static extern bool TestFirstTrue(Vector<float> leftMask, Vector<float> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestFirstTrue_vtf64_vtf64")]
        public static extern bool TestFirstTrue(Vector<double> leftMask, Vector<double> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vti8_vti8")]
        public static extern bool TestLastTrue(Vector<sbyte> leftMask, Vector<sbyte> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vtu8_vtu8")]
        public static extern bool TestLastTrue(Vector<byte> leftMask, Vector<byte> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vti16_vti16")]
        public static extern bool TestLastTrue(Vector<short> leftMask, Vector<short> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vtu16_vtu16")]
        public static extern bool TestLastTrue(Vector<ushort> leftMask, Vector<ushort> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vti32_vti32")]
        public static extern bool TestLastTrue(Vector<int> leftMask, Vector<int> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vtu32_vtu32")]
        public static extern bool TestLastTrue(Vector<uint> leftMask, Vector<uint> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vti64_vti64")]
        public static extern bool TestLastTrue(Vector<long> leftMask, Vector<long> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vtu64_vtu64")]
        public static extern bool TestLastTrue(Vector<ulong> leftMask, Vector<ulong> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vtf32_vtf32")]
        public static extern bool TestLastTrue(Vector<float> leftMask, Vector<float> rightMask);

        [CS2X.Native("cs2x_arm_Sve_TestLastTrue_vtf64_vtf64")]
        public static extern bool TestLastTrue(Vector<double> leftMask, Vector<double> rightMask);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vti8")]
        public static extern Vector<long> AddAcross(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vtu8")]
        public static extern Vector<ulong> AddAcross(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vti16")]
        public static extern Vector<long> AddAcross(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vtu16")]
        public static extern Vector<ulong> AddAcross(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vti32")]
        public static extern Vector<long> AddAcross(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vtu32")]
        public static extern Vector<ulong> AddAcross(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vti64")]
        public static extern Vector<long> AddAcross(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vtu64")]
        public static extern Vector<ulong> AddAcross(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vtf32")]
        public static extern Vector<float> AddAcross(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_AddAcross_vtf64")]
        public static extern Vector<double> AddAcross(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_AddSequentialAcross_vtf32_vtf32")]
        public static extern Vector<float> AddSequentialAcross(Vector<float> initial, Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_AddSequentialAcross_vtf64_vtf64")]
        public static extern Vector<double> AddSequentialAcross(Vector<double> initial, Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vti8")]
        public static extern Vector<sbyte> AndAcross(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vtu8")]
        public static extern Vector<byte> AndAcross(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vti16")]
        public static extern Vector<short> AndAcross(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vtu16")]
        public static extern Vector<ushort> AndAcross(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vti32")]
        public static extern Vector<int> AndAcross(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vtu32")]
        public static extern Vector<uint> AndAcross(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vti64")]
        public static extern Vector<long> AndAcross(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_AndAcross_vtu64")]
        public static extern Vector<ulong> AndAcross(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vti8")]
        public static extern Vector<sbyte> MaxAcross(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vtu8")]
        public static extern Vector<byte> MaxAcross(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vti16")]
        public static extern Vector<short> MaxAcross(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vtu16")]
        public static extern Vector<ushort> MaxAcross(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vti32")]
        public static extern Vector<int> MaxAcross(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vtu32")]
        public static extern Vector<uint> MaxAcross(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vti64")]
        public static extern Vector<long> MaxAcross(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vtu64")]
        public static extern Vector<ulong> MaxAcross(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vtf32")]
        public static extern Vector<float> MaxAcross(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_MaxAcross_vtf64")]
        public static extern Vector<double> MaxAcross(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_MaxNumberAcross_vtf32")]
        public static extern Vector<float> MaxNumberAcross(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_MaxNumberAcross_vtf64")]
        public static extern Vector<double> MaxNumberAcross(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vti8")]
        public static extern Vector<sbyte> MinAcross(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vtu8")]
        public static extern Vector<byte> MinAcross(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vti16")]
        public static extern Vector<short> MinAcross(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vtu16")]
        public static extern Vector<ushort> MinAcross(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vti32")]
        public static extern Vector<int> MinAcross(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vtu32")]
        public static extern Vector<uint> MinAcross(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vti64")]
        public static extern Vector<long> MinAcross(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vtu64")]
        public static extern Vector<ulong> MinAcross(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vtf32")]
        public static extern Vector<float> MinAcross(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_MinAcross_vtf64")]
        public static extern Vector<double> MinAcross(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_MinNumberAcross_vtf32")]
        public static extern Vector<float> MinNumberAcross(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve_MinNumberAcross_vtf64")]
        public static extern Vector<double> MinNumberAcross(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vti8")]
        public static extern Vector<sbyte> OrAcross(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vtu8")]
        public static extern Vector<byte> OrAcross(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vti16")]
        public static extern Vector<short> OrAcross(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vtu16")]
        public static extern Vector<ushort> OrAcross(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vti32")]
        public static extern Vector<int> OrAcross(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vtu32")]
        public static extern Vector<uint> OrAcross(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vti64")]
        public static extern Vector<long> OrAcross(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_OrAcross_vtu64")]
        public static extern Vector<ulong> OrAcross(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vti8")]
        public static extern Vector<sbyte> XorAcross(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vtu8")]
        public static extern Vector<byte> XorAcross(Vector<byte> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vti16")]
        public static extern Vector<short> XorAcross(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vtu16")]
        public static extern Vector<ushort> XorAcross(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vti32")]
        public static extern Vector<int> XorAcross(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vtu32")]
        public static extern Vector<uint> XorAcross(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vti64")]
        public static extern Vector<long> XorAcross(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve_XorAcross_vtu64")]
        public static extern Vector<ulong> XorAcross(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve_AddRotateComplex128_vtf64_vtf64_i32")]
        private static extern Vector<double> AddRotateComplex128(Vector<double> left, Vector<double> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve_AddRotateComplex128_vtf32_vtf32_i32")]
        private static extern Vector<float> AddRotateComplex128(Vector<float> left, Vector<float> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve_DotProductBySelectedScalar128_vti32_vti8_vti8_i32")]
        private static extern Vector<int> DotProductBySelectedScalar128(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_DotProductBySelectedScalar128_vti64_vti16_vti16_i32")]
        private static extern Vector<long> DotProductBySelectedScalar128(Vector<long> addend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_DotProductBySelectedScalar128_vtu32_vtu8_vtu8_i32")]
        private static extern Vector<uint> DotProductBySelectedScalar128(Vector<uint> addend, Vector<byte> left, Vector<byte> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_DotProductBySelectedScalar128_vtu64_vtu16_vtu16_i32")]
        private static extern Vector<ulong> DotProductBySelectedScalar128(Vector<ulong> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vtu8_u8")]
        private static extern Vector<byte> DuplicateSelectedScalarToVector128(Vector<byte> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vtf64_u8")]
        private static extern Vector<double> DuplicateSelectedScalarToVector128(Vector<double> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vtf32_u8")]
        private static extern Vector<float> DuplicateSelectedScalarToVector128(Vector<float> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vti32_u8")]
        private static extern Vector<int> DuplicateSelectedScalarToVector128(Vector<int> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vti64_u8")]
        private static extern Vector<long> DuplicateSelectedScalarToVector128(Vector<long> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vti8_u8")]
        private static extern Vector<sbyte> DuplicateSelectedScalarToVector128(Vector<sbyte> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vti16_u8")]
        private static extern Vector<short> DuplicateSelectedScalarToVector128(Vector<short> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vtu32_u8")]
        private static extern Vector<uint> DuplicateSelectedScalarToVector128(Vector<uint> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vtu64_u8")]
        private static extern Vector<ulong> DuplicateSelectedScalarToVector128(Vector<ulong> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_DuplicateSelectedScalarToVector128_vtu16_u8")]
        private static extern Vector<ushort> DuplicateSelectedScalarToVector128(Vector<ushort> data, byte index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vtu8_vtu8_i32")]
        private static extern Vector<byte> ExtractVector128(Vector<byte> upper, Vector<byte> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vtf64_vtf64_i32")]
        private static extern Vector<double> ExtractVector128(Vector<double> upper, Vector<double> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vtf32_vtf32_i32")]
        private static extern Vector<float> ExtractVector128(Vector<float> upper, Vector<float> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vti32_vti32_i32")]
        private static extern Vector<int> ExtractVector128(Vector<int> upper, Vector<int> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vti64_vti64_i32")]
        private static extern Vector<long> ExtractVector128(Vector<long> upper, Vector<long> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vti8_vti8_i32")]
        private static extern Vector<sbyte> ExtractVector128(Vector<sbyte> upper, Vector<sbyte> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vti16_vti16_i32")]
        private static extern Vector<short> ExtractVector128(Vector<short> upper, Vector<short> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vtu32_vtu32_i32")]
        private static extern Vector<uint> ExtractVector128(Vector<uint> upper, Vector<uint> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> ExtractVector128(Vector<ulong> upper, Vector<ulong> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_ExtractVector128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> ExtractVector128(Vector<ushort> upper, Vector<ushort> lower, int index);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplyAddBySelectedScalar128_vtf64_vtf64_vtf64_i32")]
        private static extern Vector<double> FusedMultiplyAddBySelectedScalar128(Vector<double> addend, Vector<double> left, Vector<double> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplyAddBySelectedScalar128_vtf32_vtf32_vtf32_i32")]
        private static extern Vector<float> FusedMultiplyAddBySelectedScalar128(Vector<float> addend, Vector<float> left, Vector<float> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplySubtractBySelectedScalar128_vtf64_vtf64_vtf64_i32")]
        private static extern Vector<double> FusedMultiplySubtractBySelectedScalar128(Vector<double> minuend, Vector<double> left, Vector<double> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_FusedMultiplySubtractBySelectedScalar128_vtf32_vtf32_vtf32_i32")]
        private static extern Vector<float> FusedMultiplySubtractBySelectedScalar128(Vector<float> minuend, Vector<float> left, Vector<float> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAddRotateComplex128_vtf64_vtf64_vtf64_i32")]
        private static extern Vector<double> MultiplyAddRotateComplex128(Vector<double> addend, Vector<double> left, Vector<double> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAddRotateComplex128_vtf32_vtf32_vtf32_i32")]
        private static extern Vector<float> MultiplyAddRotateComplex128(Vector<float> addend, Vector<float> left, Vector<float> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve_MultiplyAddRotateComplexBySelectedScalar128_vtf32_vtf32_vtf32_i32_i32")]
        private static extern Vector<float> MultiplyAddRotateComplexBySelectedScalar128(Vector<float> addend, Vector<float> left, Vector<float> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve_MultiplyBySelectedScalar128_vtf64_vtf64_i32")]
        private static extern Vector<double> MultiplyBySelectedScalar128(Vector<double> left, Vector<double> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_MultiplyBySelectedScalar128_vtf32_vtf32_i32")]
        private static extern Vector<float> MultiplyBySelectedScalar128(Vector<float> left, Vector<float> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmeticForDivide128_vti32_i32")]
        private static extern Vector<int> ShiftRightArithmeticForDivide128(Vector<int> value, int control);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmeticForDivide128_vti64_i32")]
        private static extern Vector<long> ShiftRightArithmeticForDivide128(Vector<long> value, int control);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmeticForDivide128_vti8_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticForDivide128(Vector<sbyte> value, int control);

        [CS2X.Native("cs2x_arm_Sve_ShiftRightArithmeticForDivide128_vti16_i32")]
        private static extern Vector<short> ShiftRightArithmeticForDivide128(Vector<short> value, int control);

        [CS2X.Native("cs2x_arm_Sve_TrigonometricMultiplyAddCoefficient128_vtf64_vtf64_i32")]
        private static extern Vector<double> TrigonometricMultiplyAddCoefficient128(Vector<double> left, Vector<double> right, int control);

        [CS2X.Native("cs2x_arm_Sve_TrigonometricMultiplyAddCoefficient128_vtf32_vtf32_i32")]
        private static extern Vector<float> TrigonometricMultiplyAddCoefficient128(Vector<float> left, Vector<float> right, int control);

        public static Vector<double> AddRotateComplex(Vector<double> left, Vector<double> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<float> AddRotateComplex(Vector<float> left, Vector<float> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<int> DotProductBySelectedScalar(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return DotProductBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<long> DotProductBySelectedScalar(Vector<long> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return DotProductBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<uint> DotProductBySelectedScalar(Vector<uint> addend, Vector<byte> left, Vector<byte> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return DotProductBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<ulong> DotProductBySelectedScalar(Vector<ulong> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return DotProductBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<byte> DuplicateSelectedScalarToVector(Vector<byte> data, [ConstantExpected] byte index)
        {
            if (index > 63) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<double> DuplicateSelectedScalarToVector(Vector<double> data, [ConstantExpected] byte index)
        {
            if (index > 7) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<float> DuplicateSelectedScalarToVector(Vector<float> data, [ConstantExpected] byte index)
        {
            if (index > 15) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<int> DuplicateSelectedScalarToVector(Vector<int> data, [ConstantExpected] byte index)
        {
            if (index > 15) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<long> DuplicateSelectedScalarToVector(Vector<long> data, [ConstantExpected] byte index)
        {
            if (index > 7) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<sbyte> DuplicateSelectedScalarToVector(Vector<sbyte> data, [ConstantExpected] byte index)
        {
            if (index > 63) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<short> DuplicateSelectedScalarToVector(Vector<short> data, [ConstantExpected] byte index)
        {
            if (index > 31) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<uint> DuplicateSelectedScalarToVector(Vector<uint> data, [ConstantExpected] byte index)
        {
            if (index > 15) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<ulong> DuplicateSelectedScalarToVector(Vector<ulong> data, [ConstantExpected] byte index)
        {
            if (index > 7) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<ushort> DuplicateSelectedScalarToVector(Vector<ushort> data, [ConstantExpected] byte index)
        {
            if (index > 31) throw new ArgumentOutOfRangeException("index");
            return DuplicateSelectedScalarToVector128(data, index);
        }

        public static Vector<byte> ExtractVector(Vector<byte> upper, Vector<byte> lower, [ConstantExpected] byte index)
        {
            if (index > 15) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<double> ExtractVector(Vector<double> upper, Vector<double> lower, [ConstantExpected] byte index)
        {
            if (index > 1) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<float> ExtractVector(Vector<float> upper, Vector<float> lower, [ConstantExpected] byte index)
        {
            if (index > 3) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<int> ExtractVector(Vector<int> upper, Vector<int> lower, [ConstantExpected] byte index)
        {
            if (index > 3) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<long> ExtractVector(Vector<long> upper, Vector<long> lower, [ConstantExpected] byte index)
        {
            if (index > 1) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<sbyte> ExtractVector(Vector<sbyte> upper, Vector<sbyte> lower, [ConstantExpected] byte index)
        {
            if (index > 15) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<short> ExtractVector(Vector<short> upper, Vector<short> lower, [ConstantExpected] byte index)
        {
            if (index > 7) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<uint> ExtractVector(Vector<uint> upper, Vector<uint> lower, [ConstantExpected] byte index)
        {
            if (index > 3) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<ulong> ExtractVector(Vector<ulong> upper, Vector<ulong> lower, [ConstantExpected] byte index)
        {
            if (index > 1) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<ushort> ExtractVector(Vector<ushort> upper, Vector<ushort> lower, [ConstantExpected] byte index)
        {
            if (index > 7) throw new ArgumentOutOfRangeException("index");
            return ExtractVector128(upper, lower, index);
        }

        public static Vector<double> FusedMultiplyAddBySelectedScalar(Vector<double> addend, Vector<double> left, Vector<double> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return FusedMultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<float> FusedMultiplyAddBySelectedScalar(Vector<float> addend, Vector<float> left, Vector<float> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return FusedMultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<double> FusedMultiplySubtractBySelectedScalar(Vector<double> minuend, Vector<double> left, Vector<double> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return FusedMultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<float> FusedMultiplySubtractBySelectedScalar(Vector<float> minuend, Vector<float> left, Vector<float> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return FusedMultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<double> MultiplyAddRotateComplex(Vector<double> addend, Vector<double> left, Vector<double> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<float> MultiplyAddRotateComplex(Vector<float> addend, Vector<float> left, Vector<float> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<float> MultiplyAddRotateComplexBySelectedScalar(Vector<float> addend, Vector<float> left, Vector<float> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplexBySelectedScalar128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<double> MultiplyBySelectedScalar(Vector<double> left, Vector<double> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<float> MultiplyBySelectedScalar(Vector<float> left, Vector<float> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<short> SaturatingDecrementBy16BitElementCount(Vector<short> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return SubtractSaturate(value, new Vector<short>((short)(ElementsOf(pattern, 8) * scale)));
        }

        public static Vector<ushort> SaturatingDecrementBy16BitElementCount(Vector<ushort> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return SubtractSaturate(value, new Vector<ushort>((ushort)(ElementsOf(pattern, 8) * scale)));
        }

        public static int SaturatingDecrementBy16BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value - ElementsOf(pattern, 8) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingDecrementBy16BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 8) * scale; return value < long.MinValue + by ? long.MinValue : value - by;
        }

        public static uint SaturatingDecrementBy16BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value - ElementsOf(pattern, 8) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingDecrementBy16BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 8) * scale); ulong result = unchecked(value - by); return result > value ? 0UL : result;
        }

        public static Vector<int> SaturatingDecrementBy32BitElementCount(Vector<int> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return SubtractSaturate(value, new Vector<int>((int)(ElementsOf(pattern, 4) * scale)));
        }

        public static Vector<uint> SaturatingDecrementBy32BitElementCount(Vector<uint> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return SubtractSaturate(value, new Vector<uint>((uint)(ElementsOf(pattern, 4) * scale)));
        }

        public static int SaturatingDecrementBy32BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value - ElementsOf(pattern, 4) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingDecrementBy32BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 4) * scale; return value < long.MinValue + by ? long.MinValue : value - by;
        }

        public static uint SaturatingDecrementBy32BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value - ElementsOf(pattern, 4) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingDecrementBy32BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 4) * scale); ulong result = unchecked(value - by); return result > value ? 0UL : result;
        }

        public static Vector<long> SaturatingDecrementBy64BitElementCount(Vector<long> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return SubtractSaturate(value, new Vector<long>((long)(ElementsOf(pattern, 2) * scale)));
        }

        public static Vector<ulong> SaturatingDecrementBy64BitElementCount(Vector<ulong> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return SubtractSaturate(value, new Vector<ulong>((ulong)(ElementsOf(pattern, 2) * scale)));
        }

        public static int SaturatingDecrementBy64BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value - ElementsOf(pattern, 2) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingDecrementBy64BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 2) * scale; return value < long.MinValue + by ? long.MinValue : value - by;
        }

        public static uint SaturatingDecrementBy64BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value - ElementsOf(pattern, 2) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingDecrementBy64BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 2) * scale); ulong result = unchecked(value - by); return result > value ? 0UL : result;
        }

        public static int SaturatingDecrementBy8BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value - ElementsOf(pattern, 16) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingDecrementBy8BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 16) * scale; return value < long.MinValue + by ? long.MinValue : value - by;
        }

        public static uint SaturatingDecrementBy8BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value - ElementsOf(pattern, 16) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingDecrementBy8BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 16) * scale); ulong result = unchecked(value - by); return result > value ? 0UL : result;
        }

        public static Vector<short> SaturatingIncrementBy16BitElementCount(Vector<short> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return AddSaturate(value, new Vector<short>((short)(ElementsOf(pattern, 8) * scale)));
        }

        public static Vector<ushort> SaturatingIncrementBy16BitElementCount(Vector<ushort> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return AddSaturate(value, new Vector<ushort>((ushort)(ElementsOf(pattern, 8) * scale)));
        }

        public static int SaturatingIncrementBy16BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value + ElementsOf(pattern, 8) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingIncrementBy16BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 8) * scale; return value > long.MaxValue - by ? long.MaxValue : value + by;
        }

        public static uint SaturatingIncrementBy16BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value + ElementsOf(pattern, 8) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingIncrementBy16BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 8) * scale); ulong result = unchecked(value + by); return result < value ? ulong.MaxValue : result;
        }

        public static Vector<int> SaturatingIncrementBy32BitElementCount(Vector<int> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return AddSaturate(value, new Vector<int>((int)(ElementsOf(pattern, 4) * scale)));
        }

        public static Vector<uint> SaturatingIncrementBy32BitElementCount(Vector<uint> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return AddSaturate(value, new Vector<uint>((uint)(ElementsOf(pattern, 4) * scale)));
        }

        public static int SaturatingIncrementBy32BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value + ElementsOf(pattern, 4) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingIncrementBy32BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 4) * scale; return value > long.MaxValue - by ? long.MaxValue : value + by;
        }

        public static uint SaturatingIncrementBy32BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value + ElementsOf(pattern, 4) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingIncrementBy32BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 4) * scale); ulong result = unchecked(value + by); return result < value ? ulong.MaxValue : result;
        }

        public static Vector<long> SaturatingIncrementBy64BitElementCount(Vector<long> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return AddSaturate(value, new Vector<long>((long)(ElementsOf(pattern, 2) * scale)));
        }

        public static Vector<ulong> SaturatingIncrementBy64BitElementCount(Vector<ulong> value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return AddSaturate(value, new Vector<ulong>((ulong)(ElementsOf(pattern, 2) * scale)));
        }

        public static int SaturatingIncrementBy64BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value + ElementsOf(pattern, 2) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingIncrementBy64BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 2) * scale; return value > long.MaxValue - by ? long.MaxValue : value + by;
        }

        public static uint SaturatingIncrementBy64BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value + ElementsOf(pattern, 2) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingIncrementBy64BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 2) * scale); ulong result = unchecked(value + by); return result < value ? ulong.MaxValue : result;
        }

        public static int SaturatingIncrementBy8BitElementCount(int value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (int)Math.Clamp((long)value + ElementsOf(pattern, 16) * scale, int.MinValue, int.MaxValue);
        }

        public static long SaturatingIncrementBy8BitElementCount(long value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            long by = ElementsOf(pattern, 16) * scale; return value > long.MaxValue - by ? long.MaxValue : value + by;
        }

        public static uint SaturatingIncrementBy8BitElementCount(uint value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            return (uint)Math.Clamp((long)value + ElementsOf(pattern, 16) * scale, 0L, uint.MaxValue);
        }

        public static ulong SaturatingIncrementBy8BitElementCount(ulong value, [ConstantExpected] byte scale, [ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All)
        {
            if (scale < 1 || scale > 16) throw new ArgumentOutOfRangeException("scale");
            ulong by = (ulong)(ElementsOf(pattern, 16) * scale); ulong result = unchecked(value + by); return result < value ? ulong.MaxValue : result;
        }

        public static Vector<int> ShiftRightArithmeticForDivide(Vector<int> value, [ConstantExpected] byte control)
        {
            if (control < 1 || control > 32) throw new ArgumentOutOfRangeException("control");
            return ShiftRightArithmeticForDivide128(value, control);
        }

        public static Vector<long> ShiftRightArithmeticForDivide(Vector<long> value, [ConstantExpected] byte control)
        {
            if (control < 1 || control > 64) throw new ArgumentOutOfRangeException("control");
            return ShiftRightArithmeticForDivide128(value, control);
        }

        public static Vector<sbyte> ShiftRightArithmeticForDivide(Vector<sbyte> value, [ConstantExpected] byte control)
        {
            if (control < 1 || control > 8) throw new ArgumentOutOfRangeException("control");
            return ShiftRightArithmeticForDivide128(value, control);
        }

        public static Vector<short> ShiftRightArithmeticForDivide(Vector<short> value, [ConstantExpected] byte control)
        {
            if (control < 1 || control > 16) throw new ArgumentOutOfRangeException("control");
            return ShiftRightArithmeticForDivide128(value, control);
        }

        public static Vector<double> TrigonometricMultiplyAddCoefficient(Vector<double> left, Vector<double> right, [ConstantExpected] byte control)
        {
            if (control > 7) throw new ArgumentOutOfRangeException("control");
            return TrigonometricMultiplyAddCoefficient128(left, right, control);
        }

        public static Vector<float> TrigonometricMultiplyAddCoefficient(Vector<float> left, Vector<float> right, [ConstantExpected] byte control)
        {
            if (control > 7) throw new ArgumentOutOfRangeException("control");
            return TrigonometricMultiplyAddCoefficient128(left, right, control);
        }

        private static int ElementsOf(SveMaskPattern pattern, int count)
        {
            switch (pattern)
            {
                case SveMaskPattern.All:
                case SveMaskPattern.LargestPowerOf2: return count;
                case SveMaskPattern.LargestMultipleOf4: return count & ~3;
                case SveMaskPattern.LargestMultipleOf3: return count - count % 3;
                case SveMaskPattern.VectorCount16: return count >= 16 ? 16 : 0;
            }
            int named = (int)pattern;
            return named >= 1 && named <= 8 && named <= count ? named : 0;
        }

        public static ulong Count8BitElements([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => (ulong)ElementsOf(pattern, 16);

        public static ulong Count16BitElements([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => (ulong)ElementsOf(pattern, 8);

        public static ulong Count32BitElements([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => (ulong)ElementsOf(pattern, 4);

        public static ulong Count64BitElements([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => (ulong)ElementsOf(pattern, 2);

        public static Vector<sbyte> CreateFalseMaskSByte() => default;

        public static Vector<byte> CreateFalseMaskByte() => default;

        public static Vector<short> CreateFalseMaskInt16() => default;

        public static Vector<ushort> CreateFalseMaskUInt16() => default;

        public static Vector<int> CreateFalseMaskInt32() => default;

        public static Vector<uint> CreateFalseMaskUInt32() => default;

        public static Vector<long> CreateFalseMaskInt64() => default;

        public static Vector<ulong> CreateFalseMaskUInt64() => default;

        public static Vector<float> CreateFalseMaskSingle() => default;

        public static Vector<double> CreateFalseMaskDouble() => default;

        public static Vector<sbyte> CreateTrueMaskSByte([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskSByte(0, ElementsOf(pattern, 16));

        public static Vector<byte> CreateTrueMaskByte([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskByte(0, ElementsOf(pattern, 16));

        public static Vector<short> CreateTrueMaskInt16([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskInt16(0, ElementsOf(pattern, 8));

        public static Vector<ushort> CreateTrueMaskUInt16([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskUInt16(0, ElementsOf(pattern, 8));

        public static Vector<int> CreateTrueMaskInt32([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskInt32(0, ElementsOf(pattern, 4));

        public static Vector<uint> CreateTrueMaskUInt32([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskUInt32(0, ElementsOf(pattern, 4));

        public static Vector<long> CreateTrueMaskInt64([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskInt64(0, ElementsOf(pattern, 2));

        public static Vector<ulong> CreateTrueMaskUInt64([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskUInt64(0, ElementsOf(pattern, 2));

        public static Vector<float> CreateTrueMaskSingle([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskSingle(0, ElementsOf(pattern, 4));

        public static Vector<double> CreateTrueMaskDouble([ConstantExpected] SveMaskPattern pattern = SveMaskPattern.All) => CreateWhileLessThanMaskDouble(0, ElementsOf(pattern, 2));
    }
}

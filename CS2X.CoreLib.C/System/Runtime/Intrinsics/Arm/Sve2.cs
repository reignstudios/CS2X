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
    /// <summary>SVE2. IsSupported is true in a build with "--simd-extension sve2" (which needs "--simd-level armv8-a").</summary>
    [CS2X.NativeFeature("intrinsics-arm-sve2")]
    public abstract class Sve2 : Sve
    {
        internal Sve2() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_arm_Sve2_IsSupported")] get; }

        [CS2X.Native("cs2x_arm_Sve2_AbsSaturate_vti32")]
        public static extern Vector<int> AbsSaturate(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve2_AbsSaturate_vti64")]
        public static extern Vector<long> AbsSaturate(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve2_AbsSaturate_vti8")]
        public static extern Vector<sbyte> AbsSaturate(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve2_AbsSaturate_vti16")]
        public static extern Vector<short> AbsSaturate(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> AbsoluteDifferenceAdd(Vector<byte> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vti32_vti32_vti32")]
        public static extern Vector<int> AbsoluteDifferenceAdd(Vector<int> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vti64_vti64_vti64")]
        public static extern Vector<long> AbsoluteDifferenceAdd(Vector<long> addend, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vti8_vti8_vti8")]
        public static extern Vector<sbyte> AbsoluteDifferenceAdd(Vector<sbyte> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vti16_vti16_vti16")]
        public static extern Vector<short> AbsoluteDifferenceAdd(Vector<short> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> AbsoluteDifferenceAdd(Vector<uint> addend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> AbsoluteDifferenceAdd(Vector<ulong> addend, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceAdd_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> AbsoluteDifferenceAdd(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningEven_vtu8_vtu8")]
        public static extern Vector<ushort> AbsoluteDifferenceWideningEven(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningEven_vti32_vti32")]
        public static extern Vector<long> AbsoluteDifferenceWideningEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningEven_vti8_vti8")]
        public static extern Vector<short> AbsoluteDifferenceWideningEven(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningEven_vti16_vti16")]
        public static extern Vector<int> AbsoluteDifferenceWideningEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningEven_vtu32_vtu32")]
        public static extern Vector<ulong> AbsoluteDifferenceWideningEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningEven_vtu16_vtu16")]
        public static extern Vector<uint> AbsoluteDifferenceWideningEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddEven_vti32_vti16_vti16")]
        public static extern Vector<int> AbsoluteDifferenceWideningLowerAndAddEven(Vector<int> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddEven_vti64_vti32_vti32")]
        public static extern Vector<long> AbsoluteDifferenceWideningLowerAndAddEven(Vector<long> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddEven_vti16_vti8_vti8")]
        public static extern Vector<short> AbsoluteDifferenceWideningLowerAndAddEven(Vector<short> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddEven_vtu32_vtu16_vtu16")]
        public static extern Vector<uint> AbsoluteDifferenceWideningLowerAndAddEven(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddEven_vtu64_vtu32_vtu32")]
        public static extern Vector<ulong> AbsoluteDifferenceWideningLowerAndAddEven(Vector<ulong> addend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddEven_vtu16_vtu8_vtu8")]
        public static extern Vector<ushort> AbsoluteDifferenceWideningLowerAndAddEven(Vector<ushort> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddOdd_vti32_vti16_vti16")]
        public static extern Vector<int> AbsoluteDifferenceWideningLowerAndAddOdd(Vector<int> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddOdd_vti64_vti32_vti32")]
        public static extern Vector<long> AbsoluteDifferenceWideningLowerAndAddOdd(Vector<long> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddOdd_vti16_vti8_vti8")]
        public static extern Vector<short> AbsoluteDifferenceWideningLowerAndAddOdd(Vector<short> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddOdd_vtu32_vtu16_vtu16")]
        public static extern Vector<uint> AbsoluteDifferenceWideningLowerAndAddOdd(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddOdd_vtu64_vtu32_vtu32")]
        public static extern Vector<ulong> AbsoluteDifferenceWideningLowerAndAddOdd(Vector<ulong> addend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningLowerAndAddOdd_vtu16_vtu8_vtu8")]
        public static extern Vector<ushort> AbsoluteDifferenceWideningLowerAndAddOdd(Vector<ushort> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningOdd_vtu8_vtu8")]
        public static extern Vector<ushort> AbsoluteDifferenceWideningOdd(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningOdd_vti32_vti32")]
        public static extern Vector<long> AbsoluteDifferenceWideningOdd(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningOdd_vti8_vti8")]
        public static extern Vector<short> AbsoluteDifferenceWideningOdd(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningOdd_vti16_vti16")]
        public static extern Vector<int> AbsoluteDifferenceWideningOdd(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningOdd_vtu32_vtu32")]
        public static extern Vector<ulong> AbsoluteDifferenceWideningOdd(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AbsoluteDifferenceWideningOdd_vtu16_vtu16")]
        public static extern Vector<uint> AbsoluteDifferenceWideningOdd(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddCarryWideningEven_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> AddCarryWideningEven(Vector<uint> left, Vector<uint> right, Vector<uint> carry);

        [CS2X.Native("cs2x_arm_Sve2_AddCarryWideningEven_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> AddCarryWideningEven(Vector<ulong> left, Vector<ulong> right, Vector<ulong> carry);

        [CS2X.Native("cs2x_arm_Sve2_AddCarryWideningOdd_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> AddCarryWideningOdd(Vector<uint> left, Vector<uint> right, Vector<uint> carry);

        [CS2X.Native("cs2x_arm_Sve2_AddCarryWideningOdd_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> AddCarryWideningOdd(Vector<ulong> left, Vector<ulong> right, Vector<ulong> carry);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingEven_vti32_vti32")]
        public static extern Vector<short> AddHighNarrowingEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingEven_vti64_vti64")]
        public static extern Vector<int> AddHighNarrowingEven(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingEven_vti16_vti16")]
        public static extern Vector<sbyte> AddHighNarrowingEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingEven_vtu32_vtu32")]
        public static extern Vector<ushort> AddHighNarrowingEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingEven_vtu64_vtu64")]
        public static extern Vector<uint> AddHighNarrowingEven(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingEven_vtu16_vtu16")]
        public static extern Vector<byte> AddHighNarrowingEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingOdd_vtu8_vtu16_vtu16")]
        public static extern Vector<byte> AddHighNarrowingOdd(Vector<byte> even, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingOdd_vti32_vti64_vti64")]
        public static extern Vector<int> AddHighNarrowingOdd(Vector<int> even, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingOdd_vti8_vti16_vti16")]
        public static extern Vector<sbyte> AddHighNarrowingOdd(Vector<sbyte> even, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingOdd_vti16_vti32_vti32")]
        public static extern Vector<short> AddHighNarrowingOdd(Vector<short> even, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingOdd_vtu32_vtu64_vtu64")]
        public static extern Vector<uint> AddHighNarrowingOdd(Vector<uint> even, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AddHighNarrowingOdd_vtu16_vtu32_vtu32")]
        public static extern Vector<ushort> AddHighNarrowingOdd(Vector<ushort> even, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vtu8_vtu8")]
        public static extern Vector<byte> AddPairwise(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vtf64_vtf64")]
        public static extern Vector<double> AddPairwise(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vtf32_vtf32")]
        public static extern Vector<float> AddPairwise(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vti32_vti32")]
        public static extern Vector<int> AddPairwise(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vti64_vti64")]
        public static extern Vector<long> AddPairwise(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vti8_vti8")]
        public static extern Vector<sbyte> AddPairwise(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vti16_vti16")]
        public static extern Vector<short> AddPairwise(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vtu32_vtu32")]
        public static extern Vector<uint> AddPairwise(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vtu64_vtu64")]
        public static extern Vector<ulong> AddPairwise(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwise_vtu16_vtu16")]
        public static extern Vector<ushort> AddPairwise(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwiseWideningAndAdd_vti32_vti16")]
        public static extern Vector<int> AddPairwiseWideningAndAdd(Vector<int> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwiseWideningAndAdd_vti64_vti32")]
        public static extern Vector<long> AddPairwiseWideningAndAdd(Vector<long> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwiseWideningAndAdd_vti16_vti8")]
        public static extern Vector<short> AddPairwiseWideningAndAdd(Vector<short> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwiseWideningAndAdd_vtu32_vtu16")]
        public static extern Vector<uint> AddPairwiseWideningAndAdd(Vector<uint> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwiseWideningAndAdd_vtu64_vtu32")]
        public static extern Vector<ulong> AddPairwiseWideningAndAdd(Vector<ulong> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddPairwiseWideningAndAdd_vtu16_vtu8")]
        public static extern Vector<ushort> AddPairwiseWideningAndAdd(Vector<ushort> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingEven_vti32_vti32")]
        public static extern Vector<short> AddRoundedHighNarrowingEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingEven_vti64_vti64")]
        public static extern Vector<int> AddRoundedHighNarrowingEven(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingEven_vti16_vti16")]
        public static extern Vector<sbyte> AddRoundedHighNarrowingEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingEven_vtu32_vtu32")]
        public static extern Vector<ushort> AddRoundedHighNarrowingEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingEven_vtu64_vtu64")]
        public static extern Vector<uint> AddRoundedHighNarrowingEven(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingEven_vtu16_vtu16")]
        public static extern Vector<byte> AddRoundedHighNarrowingEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingOdd_vtu8_vtu16_vtu16")]
        public static extern Vector<byte> AddRoundedHighNarrowingOdd(Vector<byte> even, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingOdd_vti32_vti64_vti64")]
        public static extern Vector<int> AddRoundedHighNarrowingOdd(Vector<int> even, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingOdd_vti8_vti16_vti16")]
        public static extern Vector<sbyte> AddRoundedHighNarrowingOdd(Vector<sbyte> even, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingOdd_vti16_vti32_vti32")]
        public static extern Vector<short> AddRoundedHighNarrowingOdd(Vector<short> even, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingOdd_vtu32_vtu64_vtu64")]
        public static extern Vector<uint> AddRoundedHighNarrowingOdd(Vector<uint> even, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AddRoundedHighNarrowingOdd_vtu16_vtu32_vtu32")]
        public static extern Vector<ushort> AddRoundedHighNarrowingOdd(Vector<ushort> even, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu8_vtu8")]
        public static new extern Vector<byte> AddSaturate(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu8_vti8")]
        public static extern Vector<byte> AddSaturate(Vector<byte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti32_vti32")]
        public static new extern Vector<int> AddSaturate(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti32_vtu32")]
        public static extern Vector<int> AddSaturate(Vector<int> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti64_vti64")]
        public static new extern Vector<long> AddSaturate(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti64_vtu64")]
        public static extern Vector<long> AddSaturate(Vector<long> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti8_vtu8")]
        public static extern Vector<sbyte> AddSaturate(Vector<sbyte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti8_vti8")]
        public static new extern Vector<sbyte> AddSaturate(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti16_vti16")]
        public static new extern Vector<short> AddSaturate(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vti16_vtu16")]
        public static extern Vector<short> AddSaturate(Vector<short> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu32_vti32")]
        public static extern Vector<uint> AddSaturate(Vector<uint> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu32_vtu32")]
        public static new extern Vector<uint> AddSaturate(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu64_vti64")]
        public static extern Vector<ulong> AddSaturate(Vector<ulong> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu64_vtu64")]
        public static new extern Vector<ulong> AddSaturate(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu16_vti16")]
        public static extern Vector<ushort> AddSaturate(Vector<ushort> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturate_vtu16_vtu16")]
        public static new extern Vector<ushort> AddSaturate(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vtu8_vtu8")]
        public static extern Vector<ushort> AddWideningEven(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vti32_vti32")]
        public static extern Vector<long> AddWideningEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vti32_vti16")]
        public static extern Vector<int> AddWideningEven(Vector<int> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vti64_vti32")]
        public static extern Vector<long> AddWideningEven(Vector<long> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vti8_vti8")]
        public static extern Vector<short> AddWideningEven(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vti16_vti8")]
        public static extern Vector<short> AddWideningEven(Vector<short> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vti16_vti16")]
        public static extern Vector<int> AddWideningEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vtu32_vtu32")]
        public static extern Vector<ulong> AddWideningEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vtu32_vtu16")]
        public static extern Vector<uint> AddWideningEven(Vector<uint> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vtu64_vtu32")]
        public static extern Vector<ulong> AddWideningEven(Vector<ulong> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vtu16_vtu8")]
        public static extern Vector<ushort> AddWideningEven(Vector<ushort> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEven_vtu16_vtu16")]
        public static extern Vector<uint> AddWideningEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEvenOdd_vti32_vti32")]
        public static extern Vector<long> AddWideningEvenOdd(Vector<int> leftEven, Vector<int> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEvenOdd_vti8_vti8")]
        public static extern Vector<short> AddWideningEvenOdd(Vector<sbyte> leftEven, Vector<sbyte> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningEvenOdd_vti16_vti16")]
        public static extern Vector<int> AddWideningEvenOdd(Vector<short> leftEven, Vector<short> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vtu8_vtu8")]
        public static extern Vector<ushort> AddWideningOdd(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vti32_vti32")]
        public static extern Vector<long> AddWideningOdd(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vti32_vti16")]
        public static extern Vector<int> AddWideningOdd(Vector<int> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vti64_vti32")]
        public static extern Vector<long> AddWideningOdd(Vector<long> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vti8_vti8")]
        public static extern Vector<short> AddWideningOdd(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vti16_vti8")]
        public static extern Vector<short> AddWideningOdd(Vector<short> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vti16_vti16")]
        public static extern Vector<int> AddWideningOdd(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vtu32_vtu32")]
        public static extern Vector<ulong> AddWideningOdd(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vtu32_vtu16")]
        public static extern Vector<uint> AddWideningOdd(Vector<uint> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vtu64_vtu32")]
        public static extern Vector<ulong> AddWideningOdd(Vector<ulong> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vtu16_vtu8")]
        public static extern Vector<ushort> AddWideningOdd(Vector<ushort> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_AddWideningOdd_vtu16_vtu16")]
        public static extern Vector<uint> AddWideningOdd(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> BitwiseClearXor(Vector<byte> xor, Vector<byte> value, Vector<byte> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vti32_vti32_vti32")]
        public static extern Vector<int> BitwiseClearXor(Vector<int> xor, Vector<int> value, Vector<int> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vti64_vti64_vti64")]
        public static extern Vector<long> BitwiseClearXor(Vector<long> xor, Vector<long> value, Vector<long> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vti8_vti8_vti8")]
        public static extern Vector<sbyte> BitwiseClearXor(Vector<sbyte> xor, Vector<sbyte> value, Vector<sbyte> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vti16_vti16_vti16")]
        public static extern Vector<short> BitwiseClearXor(Vector<short> xor, Vector<short> value, Vector<short> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> BitwiseClearXor(Vector<uint> xor, Vector<uint> value, Vector<uint> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> BitwiseClearXor(Vector<ulong> xor, Vector<ulong> value, Vector<ulong> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseClearXor_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> BitwiseClearXor(Vector<ushort> xor, Vector<ushort> value, Vector<ushort> mask);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> BitwiseSelect(Vector<byte> select, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vti32_vti32_vti32")]
        public static extern Vector<int> BitwiseSelect(Vector<int> select, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vti64_vti64_vti64")]
        public static extern Vector<long> BitwiseSelect(Vector<long> select, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vti8_vti8_vti8")]
        public static extern Vector<sbyte> BitwiseSelect(Vector<sbyte> select, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vti16_vti16_vti16")]
        public static extern Vector<short> BitwiseSelect(Vector<short> select, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> BitwiseSelect(Vector<uint> select, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> BitwiseSelect(Vector<ulong> select, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelect_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> BitwiseSelect(Vector<ushort> select, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> BitwiseSelectLeftInverted(Vector<byte> select, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vti32_vti32_vti32")]
        public static extern Vector<int> BitwiseSelectLeftInverted(Vector<int> select, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vti64_vti64_vti64")]
        public static extern Vector<long> BitwiseSelectLeftInverted(Vector<long> select, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vti8_vti8_vti8")]
        public static extern Vector<sbyte> BitwiseSelectLeftInverted(Vector<sbyte> select, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vti16_vti16_vti16")]
        public static extern Vector<short> BitwiseSelectLeftInverted(Vector<short> select, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> BitwiseSelectLeftInverted(Vector<uint> select, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> BitwiseSelectLeftInverted(Vector<ulong> select, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectLeftInverted_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> BitwiseSelectLeftInverted(Vector<ushort> select, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> BitwiseSelectRightInverted(Vector<byte> select, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vti32_vti32_vti32")]
        public static extern Vector<int> BitwiseSelectRightInverted(Vector<int> select, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vti64_vti64_vti64")]
        public static extern Vector<long> BitwiseSelectRightInverted(Vector<long> select, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vti8_vti8_vti8")]
        public static extern Vector<sbyte> BitwiseSelectRightInverted(Vector<sbyte> select, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vti16_vti16_vti16")]
        public static extern Vector<short> BitwiseSelectRightInverted(Vector<short> select, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> BitwiseSelectRightInverted(Vector<uint> select, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> BitwiseSelectRightInverted(Vector<ulong> select, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_BitwiseSelectRightInverted_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> BitwiseSelectRightInverted(Vector<ushort> select, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_ConvertToDoubleOdd_vtf32")]
        public static extern Vector<double> ConvertToDoubleOdd(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve2_ConvertToSingleEvenRoundToOdd_vtf64")]
        public static extern Vector<float> ConvertToSingleEvenRoundToOdd(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve2_ConvertToSingleOdd_vtf32_vtf64")]
        public static extern Vector<float> ConvertToSingleOdd(Vector<float> even, Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve2_ConvertToSingleOddRoundToOdd_vtf32_vtf64")]
        public static extern Vector<float> ConvertToSingleOddRoundToOdd(Vector<float> even, Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve2_CountMatchingElements_vti32_vti32_vti32")]
        public static extern Vector<uint> CountMatchingElements(Vector<int> mask, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_CountMatchingElements_vti64_vti64_vti64")]
        public static extern Vector<ulong> CountMatchingElements(Vector<long> mask, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_CountMatchingElements_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> CountMatchingElements(Vector<uint> mask, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_CountMatchingElements_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> CountMatchingElements(Vector<ulong> mask, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_CountMatchingElementsIn128BitSegments_vtu8_vtu8")]
        public static extern Vector<byte> CountMatchingElementsIn128BitSegments(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_CountMatchingElementsIn128BitSegments_vti8_vti8")]
        public static extern Vector<byte> CountMatchingElementsIn128BitSegments(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskByte_i32_i32")]
        public static extern Vector<byte> CreateWhileGreaterThanMaskByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskByte_i64_i64")]
        public static extern Vector<byte> CreateWhileGreaterThanMaskByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskByte_u32_u32")]
        public static extern Vector<byte> CreateWhileGreaterThanMaskByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskByte_u64_u64")]
        public static extern Vector<byte> CreateWhileGreaterThanMaskByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskDouble_i32_i32")]
        public static extern Vector<double> CreateWhileGreaterThanMaskDouble(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskDouble_i64_i64")]
        public static extern Vector<double> CreateWhileGreaterThanMaskDouble(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskDouble_u32_u32")]
        public static extern Vector<double> CreateWhileGreaterThanMaskDouble(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskDouble_u64_u64")]
        public static extern Vector<double> CreateWhileGreaterThanMaskDouble(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt16_i32_i32")]
        public static extern Vector<short> CreateWhileGreaterThanMaskInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt16_i64_i64")]
        public static extern Vector<short> CreateWhileGreaterThanMaskInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt16_u32_u32")]
        public static extern Vector<short> CreateWhileGreaterThanMaskInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt16_u64_u64")]
        public static extern Vector<short> CreateWhileGreaterThanMaskInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt32_i32_i32")]
        public static extern Vector<int> CreateWhileGreaterThanMaskInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt32_i64_i64")]
        public static extern Vector<int> CreateWhileGreaterThanMaskInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt32_u32_u32")]
        public static extern Vector<int> CreateWhileGreaterThanMaskInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt32_u64_u64")]
        public static extern Vector<int> CreateWhileGreaterThanMaskInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt64_i32_i32")]
        public static extern Vector<long> CreateWhileGreaterThanMaskInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt64_i64_i64")]
        public static extern Vector<long> CreateWhileGreaterThanMaskInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt64_u32_u32")]
        public static extern Vector<long> CreateWhileGreaterThanMaskInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskInt64_u64_u64")]
        public static extern Vector<long> CreateWhileGreaterThanMaskInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSByte_i32_i32")]
        public static extern Vector<sbyte> CreateWhileGreaterThanMaskSByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSByte_i64_i64")]
        public static extern Vector<sbyte> CreateWhileGreaterThanMaskSByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSByte_u32_u32")]
        public static extern Vector<sbyte> CreateWhileGreaterThanMaskSByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSByte_u64_u64")]
        public static extern Vector<sbyte> CreateWhileGreaterThanMaskSByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSingle_i32_i32")]
        public static extern Vector<float> CreateWhileGreaterThanMaskSingle(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSingle_i64_i64")]
        public static extern Vector<float> CreateWhileGreaterThanMaskSingle(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSingle_u32_u32")]
        public static extern Vector<float> CreateWhileGreaterThanMaskSingle(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskSingle_u64_u64")]
        public static extern Vector<float> CreateWhileGreaterThanMaskSingle(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt16_i32_i32")]
        public static extern Vector<ushort> CreateWhileGreaterThanMaskUInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt16_i64_i64")]
        public static extern Vector<ushort> CreateWhileGreaterThanMaskUInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt16_u32_u32")]
        public static extern Vector<ushort> CreateWhileGreaterThanMaskUInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt16_u64_u64")]
        public static extern Vector<ushort> CreateWhileGreaterThanMaskUInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt32_i32_i32")]
        public static extern Vector<uint> CreateWhileGreaterThanMaskUInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt32_i64_i64")]
        public static extern Vector<uint> CreateWhileGreaterThanMaskUInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt32_u32_u32")]
        public static extern Vector<uint> CreateWhileGreaterThanMaskUInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt32_u64_u64")]
        public static extern Vector<uint> CreateWhileGreaterThanMaskUInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt64_i32_i32")]
        public static extern Vector<ulong> CreateWhileGreaterThanMaskUInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt64_i64_i64")]
        public static extern Vector<ulong> CreateWhileGreaterThanMaskUInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt64_u32_u32")]
        public static extern Vector<ulong> CreateWhileGreaterThanMaskUInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanMaskUInt64_u64_u64")]
        public static extern Vector<ulong> CreateWhileGreaterThanMaskUInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskByte_i32_i32")]
        public static extern Vector<byte> CreateWhileGreaterThanOrEqualMaskByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskByte_i64_i64")]
        public static extern Vector<byte> CreateWhileGreaterThanOrEqualMaskByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskByte_u32_u32")]
        public static extern Vector<byte> CreateWhileGreaterThanOrEqualMaskByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskByte_u64_u64")]
        public static extern Vector<byte> CreateWhileGreaterThanOrEqualMaskByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskDouble_i32_i32")]
        public static extern Vector<double> CreateWhileGreaterThanOrEqualMaskDouble(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskDouble_i64_i64")]
        public static extern Vector<double> CreateWhileGreaterThanOrEqualMaskDouble(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskDouble_u32_u32")]
        public static extern Vector<double> CreateWhileGreaterThanOrEqualMaskDouble(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskDouble_u64_u64")]
        public static extern Vector<double> CreateWhileGreaterThanOrEqualMaskDouble(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt16_i32_i32")]
        public static extern Vector<short> CreateWhileGreaterThanOrEqualMaskInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt16_i64_i64")]
        public static extern Vector<short> CreateWhileGreaterThanOrEqualMaskInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt16_u32_u32")]
        public static extern Vector<short> CreateWhileGreaterThanOrEqualMaskInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt16_u64_u64")]
        public static extern Vector<short> CreateWhileGreaterThanOrEqualMaskInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt32_i32_i32")]
        public static extern Vector<int> CreateWhileGreaterThanOrEqualMaskInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt32_i64_i64")]
        public static extern Vector<int> CreateWhileGreaterThanOrEqualMaskInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt32_u32_u32")]
        public static extern Vector<int> CreateWhileGreaterThanOrEqualMaskInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt32_u64_u64")]
        public static extern Vector<int> CreateWhileGreaterThanOrEqualMaskInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt64_i32_i32")]
        public static extern Vector<long> CreateWhileGreaterThanOrEqualMaskInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt64_i64_i64")]
        public static extern Vector<long> CreateWhileGreaterThanOrEqualMaskInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt64_u32_u32")]
        public static extern Vector<long> CreateWhileGreaterThanOrEqualMaskInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskInt64_u64_u64")]
        public static extern Vector<long> CreateWhileGreaterThanOrEqualMaskInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSByte_i32_i32")]
        public static extern Vector<sbyte> CreateWhileGreaterThanOrEqualMaskSByte(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSByte_i64_i64")]
        public static extern Vector<sbyte> CreateWhileGreaterThanOrEqualMaskSByte(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSByte_u32_u32")]
        public static extern Vector<sbyte> CreateWhileGreaterThanOrEqualMaskSByte(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSByte_u64_u64")]
        public static extern Vector<sbyte> CreateWhileGreaterThanOrEqualMaskSByte(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSingle_i32_i32")]
        public static extern Vector<float> CreateWhileGreaterThanOrEqualMaskSingle(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSingle_i64_i64")]
        public static extern Vector<float> CreateWhileGreaterThanOrEqualMaskSingle(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSingle_u32_u32")]
        public static extern Vector<float> CreateWhileGreaterThanOrEqualMaskSingle(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskSingle_u64_u64")]
        public static extern Vector<float> CreateWhileGreaterThanOrEqualMaskSingle(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt16_i32_i32")]
        public static extern Vector<ushort> CreateWhileGreaterThanOrEqualMaskUInt16(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt16_i64_i64")]
        public static extern Vector<ushort> CreateWhileGreaterThanOrEqualMaskUInt16(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt16_u32_u32")]
        public static extern Vector<ushort> CreateWhileGreaterThanOrEqualMaskUInt16(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt16_u64_u64")]
        public static extern Vector<ushort> CreateWhileGreaterThanOrEqualMaskUInt16(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt32_i32_i32")]
        public static extern Vector<uint> CreateWhileGreaterThanOrEqualMaskUInt32(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt32_i64_i64")]
        public static extern Vector<uint> CreateWhileGreaterThanOrEqualMaskUInt32(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt32_u32_u32")]
        public static extern Vector<uint> CreateWhileGreaterThanOrEqualMaskUInt32(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt32_u64_u64")]
        public static extern Vector<uint> CreateWhileGreaterThanOrEqualMaskUInt32(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt64_i32_i32")]
        public static extern Vector<ulong> CreateWhileGreaterThanOrEqualMaskUInt64(int left, int right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt64_i64_i64")]
        public static extern Vector<ulong> CreateWhileGreaterThanOrEqualMaskUInt64(long left, long right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt64_u32_u32")]
        public static extern Vector<ulong> CreateWhileGreaterThanOrEqualMaskUInt64(uint left, uint right);

        [CS2X.Native("cs2x_arm_Sve2_CreateWhileGreaterThanOrEqualMaskUInt64_u64_u64")]
        public static extern Vector<ulong> CreateWhileGreaterThanOrEqualMaskUInt64(ulong left, ulong right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vtu8_vtu8")]
        public static extern Vector<byte> FusedAddHalving(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vti32_vti32")]
        public static extern Vector<int> FusedAddHalving(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vti64_vti64")]
        public static extern Vector<long> FusedAddHalving(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vti8_vti8")]
        public static extern Vector<sbyte> FusedAddHalving(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vti16_vti16")]
        public static extern Vector<short> FusedAddHalving(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vtu32_vtu32")]
        public static extern Vector<uint> FusedAddHalving(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vtu64_vtu64")]
        public static extern Vector<ulong> FusedAddHalving(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddHalving_vtu16_vtu16")]
        public static extern Vector<ushort> FusedAddHalving(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vtu8_vtu8")]
        public static extern Vector<byte> FusedAddRoundedHalving(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vti32_vti32")]
        public static extern Vector<int> FusedAddRoundedHalving(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vti64_vti64")]
        public static extern Vector<long> FusedAddRoundedHalving(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vti8_vti8")]
        public static extern Vector<sbyte> FusedAddRoundedHalving(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vti16_vti16")]
        public static extern Vector<short> FusedAddRoundedHalving(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vtu32_vtu32")]
        public static extern Vector<uint> FusedAddRoundedHalving(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vtu64_vtu64")]
        public static extern Vector<ulong> FusedAddRoundedHalving(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedAddRoundedHalving_vtu16_vtu16")]
        public static extern Vector<ushort> FusedAddRoundedHalving(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vtu8_vtu8")]
        public static extern Vector<byte> FusedSubtractHalving(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vti32_vti32")]
        public static extern Vector<int> FusedSubtractHalving(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vti64_vti64")]
        public static extern Vector<long> FusedSubtractHalving(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vti8_vti8")]
        public static extern Vector<sbyte> FusedSubtractHalving(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vti16_vti16")]
        public static extern Vector<short> FusedSubtractHalving(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vtu32_vtu32")]
        public static extern Vector<uint> FusedSubtractHalving(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vtu64_vtu64")]
        public static extern Vector<ulong> FusedSubtractHalving(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_FusedSubtractHalving_vtu16_vtu16")]
        public static extern Vector<ushort> FusedSubtractHalving(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> InterleavingXorEvenOdd(Vector<byte> odd, Vector<byte> leftEven, Vector<byte> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vti32_vti32_vti32")]
        public static extern Vector<int> InterleavingXorEvenOdd(Vector<int> odd, Vector<int> leftEven, Vector<int> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vti64_vti64_vti64")]
        public static extern Vector<long> InterleavingXorEvenOdd(Vector<long> odd, Vector<long> leftEven, Vector<long> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vti8_vti8_vti8")]
        public static extern Vector<sbyte> InterleavingXorEvenOdd(Vector<sbyte> odd, Vector<sbyte> leftEven, Vector<sbyte> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vti16_vti16_vti16")]
        public static extern Vector<short> InterleavingXorEvenOdd(Vector<short> odd, Vector<short> leftEven, Vector<short> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> InterleavingXorEvenOdd(Vector<uint> odd, Vector<uint> leftEven, Vector<uint> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> InterleavingXorEvenOdd(Vector<ulong> odd, Vector<ulong> leftEven, Vector<ulong> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorEvenOdd_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> InterleavingXorEvenOdd(Vector<ushort> odd, Vector<ushort> leftEven, Vector<ushort> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> InterleavingXorOddEven(Vector<byte> even, Vector<byte> leftOdd, Vector<byte> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vti32_vti32_vti32")]
        public static extern Vector<int> InterleavingXorOddEven(Vector<int> even, Vector<int> leftOdd, Vector<int> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vti64_vti64_vti64")]
        public static extern Vector<long> InterleavingXorOddEven(Vector<long> even, Vector<long> leftOdd, Vector<long> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vti8_vti8_vti8")]
        public static extern Vector<sbyte> InterleavingXorOddEven(Vector<sbyte> even, Vector<sbyte> leftOdd, Vector<sbyte> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vti16_vti16_vti16")]
        public static extern Vector<short> InterleavingXorOddEven(Vector<short> even, Vector<short> leftOdd, Vector<short> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> InterleavingXorOddEven(Vector<uint> even, Vector<uint> leftOdd, Vector<uint> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> InterleavingXorOddEven(Vector<ulong> even, Vector<ulong> leftOdd, Vector<ulong> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_InterleavingXorOddEven_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> InterleavingXorOddEven(Vector<ushort> even, Vector<ushort> leftOdd, Vector<ushort> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_Log2_vtf64")]
        public static extern Vector<long> Log2(Vector<double> value);

        [CS2X.Native("cs2x_arm_Sve2_Log2_vtf32")]
        public static extern Vector<int> Log2(Vector<float> value);

        [CS2X.Native("cs2x_arm_Sve2_Match_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> Match(Vector<byte> mask, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_Match_vti8_vti8_vti8")]
        public static extern Vector<sbyte> Match(Vector<sbyte> mask, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_Match_vti16_vti16_vti16")]
        public static extern Vector<short> Match(Vector<short> mask, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_Match_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> Match(Vector<ushort> mask, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxNumberPairwise_vtf64_vtf64")]
        public static extern Vector<double> MaxNumberPairwise(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxNumberPairwise_vtf32_vtf32")]
        public static extern Vector<float> MaxNumberPairwise(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vtu8_vtu8")]
        public static extern Vector<byte> MaxPairwise(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vtf64_vtf64")]
        public static extern Vector<double> MaxPairwise(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vtf32_vtf32")]
        public static extern Vector<float> MaxPairwise(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vti32_vti32")]
        public static extern Vector<int> MaxPairwise(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vti64_vti64")]
        public static extern Vector<long> MaxPairwise(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vti8_vti8")]
        public static extern Vector<sbyte> MaxPairwise(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vti16_vti16")]
        public static extern Vector<short> MaxPairwise(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vtu32_vtu32")]
        public static extern Vector<uint> MaxPairwise(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vtu64_vtu64")]
        public static extern Vector<ulong> MaxPairwise(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_MaxPairwise_vtu16_vtu16")]
        public static extern Vector<ushort> MaxPairwise(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MinNumberPairwise_vtf64_vtf64")]
        public static extern Vector<double> MinNumberPairwise(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve2_MinNumberPairwise_vtf32_vtf32")]
        public static extern Vector<float> MinNumberPairwise(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vtu8_vtu8")]
        public static extern Vector<byte> MinPairwise(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vtf64_vtf64")]
        public static extern Vector<double> MinPairwise(Vector<double> left, Vector<double> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vtf32_vtf32")]
        public static extern Vector<float> MinPairwise(Vector<float> left, Vector<float> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vti32_vti32")]
        public static extern Vector<int> MinPairwise(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vti64_vti64")]
        public static extern Vector<long> MinPairwise(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vti8_vti8")]
        public static extern Vector<sbyte> MinPairwise(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vti16_vti16")]
        public static extern Vector<short> MinPairwise(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vtu32_vtu32")]
        public static extern Vector<uint> MinPairwise(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vtu64_vtu64")]
        public static extern Vector<ulong> MinPairwise(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_MinPairwise_vtu16_vtu16")]
        public static extern Vector<ushort> MinPairwise(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingSaturateHigh_vti32_vti32")]
        public static extern Vector<int> MultiplyDoublingSaturateHigh(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingSaturateHigh_vti64_vti64")]
        public static extern Vector<long> MultiplyDoublingSaturateHigh(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingSaturateHigh_vti8_vti8")]
        public static extern Vector<sbyte> MultiplyDoublingSaturateHigh(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingSaturateHigh_vti16_vti16")]
        public static extern Vector<short> MultiplyDoublingSaturateHigh(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateEven_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningAndAddSaturateEven(Vector<int> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateEven_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningAndAddSaturateEven(Vector<long> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateEven_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningAndAddSaturateEven(Vector<short> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateEvenOdd_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningAndAddSaturateEvenOdd(Vector<int> addend, Vector<short> leftEven, Vector<short> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateEvenOdd_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningAndAddSaturateEvenOdd(Vector<long> addend, Vector<int> leftEven, Vector<int> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateEvenOdd_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningAndAddSaturateEvenOdd(Vector<short> addend, Vector<sbyte> leftEven, Vector<sbyte> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateOdd_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningAndAddSaturateOdd(Vector<int> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateOdd_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningAndAddSaturateOdd(Vector<long> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndAddSaturateOdd_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningAndAddSaturateOdd(Vector<short> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateEven_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningAndSubtractSaturateEven(Vector<int> minuend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateEven_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningAndSubtractSaturateEven(Vector<long> minuend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateEven_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningAndSubtractSaturateEven(Vector<short> minuend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateEvenOdd_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningAndSubtractSaturateEvenOdd(Vector<int> minuend, Vector<short> leftEven, Vector<short> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateEvenOdd_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningAndSubtractSaturateEvenOdd(Vector<long> minuend, Vector<int> leftEven, Vector<int> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateEvenOdd_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningAndSubtractSaturateEvenOdd(Vector<short> minuend, Vector<sbyte> leftEven, Vector<sbyte> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateOdd_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningAndSubtractSaturateOdd(Vector<int> minuend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateOdd_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningAndSubtractSaturateOdd(Vector<long> minuend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningAndSubtractSaturateOdd_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningAndSubtractSaturateOdd(Vector<short> minuend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateEven_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningSaturateEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateEven_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningSaturateEven(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateEven_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningSaturateEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateOdd_vti32_vti32")]
        public static extern Vector<long> MultiplyDoublingWideningSaturateOdd(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateOdd_vti8_vti8")]
        public static extern Vector<short> MultiplyDoublingWideningSaturateOdd(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateOdd_vti16_vti16")]
        public static extern Vector<int> MultiplyDoublingWideningSaturateOdd(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndAddHigh_vti32_vti32_vti32")]
        public static extern Vector<int> MultiplyRoundedDoublingSaturateAndAddHigh(Vector<int> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndAddHigh_vti64_vti64_vti64")]
        public static extern Vector<long> MultiplyRoundedDoublingSaturateAndAddHigh(Vector<long> addend, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndAddHigh_vti8_vti8_vti8")]
        public static extern Vector<sbyte> MultiplyRoundedDoublingSaturateAndAddHigh(Vector<sbyte> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndAddHigh_vti16_vti16_vti16")]
        public static extern Vector<short> MultiplyRoundedDoublingSaturateAndAddHigh(Vector<short> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndSubtractHigh_vti32_vti32_vti32")]
        public static extern Vector<int> MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<int> minuend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndSubtractHigh_vti64_vti64_vti64")]
        public static extern Vector<long> MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<long> minuend, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndSubtractHigh_vti8_vti8_vti8")]
        public static extern Vector<sbyte> MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<sbyte> minuend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateAndSubtractHigh_vti16_vti16_vti16")]
        public static extern Vector<short> MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<short> minuend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateHigh_vti32_vti32")]
        public static extern Vector<int> MultiplyRoundedDoublingSaturateHigh(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateHigh_vti64_vti64")]
        public static extern Vector<long> MultiplyRoundedDoublingSaturateHigh(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateHigh_vti8_vti8")]
        public static extern Vector<sbyte> MultiplyRoundedDoublingSaturateHigh(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateHigh_vti16_vti16")]
        public static extern Vector<short> MultiplyRoundedDoublingSaturateHigh(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEven_vtu8_vtu8")]
        public static extern Vector<ushort> MultiplyWideningEven(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEven_vti32_vti32")]
        public static extern Vector<long> MultiplyWideningEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEven_vti8_vti8")]
        public static extern Vector<short> MultiplyWideningEven(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEven_vti16_vti16")]
        public static extern Vector<int> MultiplyWideningEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEven_vtu32_vtu32")]
        public static extern Vector<ulong> MultiplyWideningEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEven_vtu16_vtu16")]
        public static extern Vector<uint> MultiplyWideningEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndAdd_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyWideningEvenAndAdd(Vector<int> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndAdd_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyWideningEvenAndAdd(Vector<long> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndAdd_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyWideningEvenAndAdd(Vector<short> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndAdd_vtu32_vtu16_vtu16")]
        public static extern Vector<uint> MultiplyWideningEvenAndAdd(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndAdd_vtu64_vtu32_vtu32")]
        public static extern Vector<ulong> MultiplyWideningEvenAndAdd(Vector<ulong> addend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndAdd_vtu16_vtu8_vtu8")]
        public static extern Vector<ushort> MultiplyWideningEvenAndAdd(Vector<ushort> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndSubtract_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyWideningEvenAndSubtract(Vector<int> minuend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndSubtract_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyWideningEvenAndSubtract(Vector<long> minuend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndSubtract_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyWideningEvenAndSubtract(Vector<short> minuend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndSubtract_vtu32_vtu16_vtu16")]
        public static extern Vector<uint> MultiplyWideningEvenAndSubtract(Vector<uint> minuend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndSubtract_vtu64_vtu32_vtu32")]
        public static extern Vector<ulong> MultiplyWideningEvenAndSubtract(Vector<ulong> minuend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningEvenAndSubtract_vtu16_vtu8_vtu8")]
        public static extern Vector<ushort> MultiplyWideningEvenAndSubtract(Vector<ushort> minuend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOdd_vtu8_vtu8")]
        public static extern Vector<ushort> MultiplyWideningOdd(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOdd_vti32_vti32")]
        public static extern Vector<long> MultiplyWideningOdd(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOdd_vti8_vti8")]
        public static extern Vector<short> MultiplyWideningOdd(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOdd_vti16_vti16")]
        public static extern Vector<int> MultiplyWideningOdd(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOdd_vtu32_vtu32")]
        public static extern Vector<ulong> MultiplyWideningOdd(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOdd_vtu16_vtu16")]
        public static extern Vector<uint> MultiplyWideningOdd(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndAdd_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyWideningOddAndAdd(Vector<int> addend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndAdd_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyWideningOddAndAdd(Vector<long> addend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndAdd_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyWideningOddAndAdd(Vector<short> addend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndAdd_vtu32_vtu16_vtu16")]
        public static extern Vector<uint> MultiplyWideningOddAndAdd(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndAdd_vtu64_vtu32_vtu32")]
        public static extern Vector<ulong> MultiplyWideningOddAndAdd(Vector<ulong> addend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndAdd_vtu16_vtu8_vtu8")]
        public static extern Vector<ushort> MultiplyWideningOddAndAdd(Vector<ushort> addend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndSubtract_vti32_vti16_vti16")]
        public static extern Vector<int> MultiplyWideningOddAndSubtract(Vector<int> minuend, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndSubtract_vti64_vti32_vti32")]
        public static extern Vector<long> MultiplyWideningOddAndSubtract(Vector<long> minuend, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndSubtract_vti16_vti8_vti8")]
        public static extern Vector<short> MultiplyWideningOddAndSubtract(Vector<short> minuend, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndSubtract_vtu32_vtu16_vtu16")]
        public static extern Vector<uint> MultiplyWideningOddAndSubtract(Vector<uint> minuend, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndSubtract_vtu64_vtu32_vtu32")]
        public static extern Vector<ulong> MultiplyWideningOddAndSubtract(Vector<ulong> minuend, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyWideningOddAndSubtract_vtu16_vtu8_vtu8")]
        public static extern Vector<ushort> MultiplyWideningOddAndSubtract(Vector<ushort> minuend, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_NegateSaturate_vti32")]
        public static extern Vector<int> NegateSaturate(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve2_NegateSaturate_vti64")]
        public static extern Vector<long> NegateSaturate(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve2_NegateSaturate_vti8")]
        public static extern Vector<sbyte> NegateSaturate(Vector<sbyte> value);

        [CS2X.Native("cs2x_arm_Sve2_NegateSaturate_vti16")]
        public static extern Vector<short> NegateSaturate(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve2_NoMatch_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> NoMatch(Vector<byte> mask, Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_NoMatch_vti8_vti8_vti8")]
        public static extern Vector<sbyte> NoMatch(Vector<sbyte> mask, Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_NoMatch_vti16_vti16_vti16")]
        public static extern Vector<short> NoMatch(Vector<short> mask, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_NoMatch_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> NoMatch(Vector<ushort> mask, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_PolynomialMultiply_vtu8_vtu8")]
        public static extern Vector<byte> PolynomialMultiply(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_PolynomialMultiply_vti8_vti8")]
        public static extern Vector<sbyte> PolynomialMultiply(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_PolynomialMultiplyWideningEven_vtu8_vtu8")]
        public static extern Vector<ushort> PolynomialMultiplyWideningEven(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_PolynomialMultiplyWideningEven_vtu32_vtu32")]
        public static extern Vector<ulong> PolynomialMultiplyWideningEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_PolynomialMultiplyWideningOdd_vtu8_vtu8")]
        public static extern Vector<ushort> PolynomialMultiplyWideningOdd(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_PolynomialMultiplyWideningOdd_vtu32_vtu32")]
        public static extern Vector<ulong> PolynomialMultiplyWideningOdd(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_ReciprocalEstimate_vtu32")]
        public static extern Vector<uint> ReciprocalEstimate(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve2_ReciprocalSqrtEstimate_vtu32")]
        public static extern Vector<uint> ReciprocalSqrtEstimate(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingLower_vti32")]
        public static extern Vector<short> SaturatingExtractNarrowingLower(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingLower_vti64")]
        public static extern Vector<int> SaturatingExtractNarrowingLower(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingLower_vti16")]
        public static extern Vector<sbyte> SaturatingExtractNarrowingLower(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingLower_vtu32")]
        public static extern Vector<ushort> SaturatingExtractNarrowingLower(Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingLower_vtu64")]
        public static extern Vector<uint> SaturatingExtractNarrowingLower(Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingLower_vtu16")]
        public static extern Vector<byte> SaturatingExtractNarrowingLower(Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingUpper_vtu8_vtu16")]
        public static extern Vector<byte> SaturatingExtractNarrowingUpper(Vector<byte> even, Vector<ushort> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingUpper_vti32_vti64")]
        public static extern Vector<int> SaturatingExtractNarrowingUpper(Vector<int> even, Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingUpper_vti8_vti16")]
        public static extern Vector<sbyte> SaturatingExtractNarrowingUpper(Vector<sbyte> even, Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingUpper_vti16_vti32")]
        public static extern Vector<short> SaturatingExtractNarrowingUpper(Vector<short> even, Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingUpper_vtu32_vtu64")]
        public static extern Vector<uint> SaturatingExtractNarrowingUpper(Vector<uint> even, Vector<ulong> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractNarrowingUpper_vtu16_vtu32")]
        public static extern Vector<ushort> SaturatingExtractNarrowingUpper(Vector<ushort> even, Vector<uint> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractUnsignedNarrowingLower_vti32")]
        public static extern Vector<ushort> SaturatingExtractUnsignedNarrowingLower(Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractUnsignedNarrowingLower_vti64")]
        public static extern Vector<uint> SaturatingExtractUnsignedNarrowingLower(Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractUnsignedNarrowingLower_vti16")]
        public static extern Vector<byte> SaturatingExtractUnsignedNarrowingLower(Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractUnsignedNarrowingUpper_vtu8_vti16")]
        public static extern Vector<byte> SaturatingExtractUnsignedNarrowingUpper(Vector<byte> even, Vector<short> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractUnsignedNarrowingUpper_vtu32_vti64")]
        public static extern Vector<uint> SaturatingExtractUnsignedNarrowingUpper(Vector<uint> even, Vector<long> value);

        [CS2X.Native("cs2x_arm_Sve2_SaturatingExtractUnsignedNarrowingUpper_vtu16_vti32")]
        public static extern Vector<ushort> SaturatingExtractUnsignedNarrowingUpper(Vector<ushort> even, Vector<int> value);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRounded_vti32_vti32")]
        public static extern Vector<int> ShiftArithmeticRounded(Vector<int> value, Vector<int> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRounded_vti64_vti64")]
        public static extern Vector<long> ShiftArithmeticRounded(Vector<long> value, Vector<long> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRounded_vti8_vti8")]
        public static extern Vector<sbyte> ShiftArithmeticRounded(Vector<sbyte> value, Vector<sbyte> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRounded_vti16_vti16")]
        public static extern Vector<short> ShiftArithmeticRounded(Vector<short> value, Vector<short> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRoundedSaturate_vti32_vti32")]
        public static extern Vector<int> ShiftArithmeticRoundedSaturate(Vector<int> value, Vector<int> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRoundedSaturate_vti64_vti64")]
        public static extern Vector<long> ShiftArithmeticRoundedSaturate(Vector<long> value, Vector<long> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRoundedSaturate_vti8_vti8")]
        public static extern Vector<sbyte> ShiftArithmeticRoundedSaturate(Vector<sbyte> value, Vector<sbyte> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticRoundedSaturate_vti16_vti16")]
        public static extern Vector<short> ShiftArithmeticRoundedSaturate(Vector<short> value, Vector<short> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticSaturate_vti32_vti32")]
        public static extern Vector<int> ShiftArithmeticSaturate(Vector<int> value, Vector<int> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticSaturate_vti64_vti64")]
        public static extern Vector<long> ShiftArithmeticSaturate(Vector<long> value, Vector<long> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticSaturate_vti8_vti8")]
        public static extern Vector<sbyte> ShiftArithmeticSaturate(Vector<sbyte> value, Vector<sbyte> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftArithmeticSaturate_vti16_vti16")]
        public static extern Vector<short> ShiftArithmeticSaturate(Vector<short> value, Vector<short> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturate_vtu8_vti8")]
        public static extern Vector<byte> ShiftLeftLogicalSaturate(Vector<byte> value, Vector<sbyte> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturate_vtu32_vti32")]
        public static extern Vector<uint> ShiftLeftLogicalSaturate(Vector<uint> value, Vector<int> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturate_vtu64_vti64")]
        public static extern Vector<ulong> ShiftLeftLogicalSaturate(Vector<ulong> value, Vector<long> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturate_vtu16_vti16")]
        public static extern Vector<ushort> ShiftLeftLogicalSaturate(Vector<ushort> value, Vector<short> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRounded_vtu8_vti8")]
        public static extern Vector<byte> ShiftLogicalRounded(Vector<byte> value, Vector<sbyte> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRounded_vtu32_vti32")]
        public static extern Vector<uint> ShiftLogicalRounded(Vector<uint> value, Vector<int> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRounded_vtu64_vti64")]
        public static extern Vector<ulong> ShiftLogicalRounded(Vector<ulong> value, Vector<long> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRounded_vtu16_vti16")]
        public static extern Vector<ushort> ShiftLogicalRounded(Vector<ushort> value, Vector<short> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRoundedSaturate_vtu8_vti8")]
        public static extern Vector<byte> ShiftLogicalRoundedSaturate(Vector<byte> value, Vector<sbyte> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRoundedSaturate_vtu32_vti32")]
        public static extern Vector<uint> ShiftLogicalRoundedSaturate(Vector<uint> value, Vector<int> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRoundedSaturate_vtu64_vti64")]
        public static extern Vector<ulong> ShiftLogicalRoundedSaturate(Vector<ulong> value, Vector<long> count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLogicalRoundedSaturate_vtu16_vti16")]
        public static extern Vector<ushort> ShiftLogicalRoundedSaturate(Vector<ushort> value, Vector<short> count);

        [CS2X.Native("cs2x_arm_Sve2_SubtractBorrowWideningEven_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> SubtractBorrowWideningEven(Vector<uint> left, Vector<uint> right, Vector<uint> borrow);

        [CS2X.Native("cs2x_arm_Sve2_SubtractBorrowWideningEven_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> SubtractBorrowWideningEven(Vector<ulong> left, Vector<ulong> right, Vector<ulong> borrow);

        [CS2X.Native("cs2x_arm_Sve2_SubtractBorrowWideningOdd_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> SubtractBorrowWideningOdd(Vector<uint> left, Vector<uint> right, Vector<uint> borrow);

        [CS2X.Native("cs2x_arm_Sve2_SubtractBorrowWideningOdd_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> SubtractBorrowWideningOdd(Vector<ulong> left, Vector<ulong> right, Vector<ulong> borrow);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingEven_vti32_vti32")]
        public static extern Vector<short> SubtractHighNarrowingEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingEven_vti64_vti64")]
        public static extern Vector<int> SubtractHighNarrowingEven(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingEven_vti16_vti16")]
        public static extern Vector<sbyte> SubtractHighNarrowingEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingEven_vtu32_vtu32")]
        public static extern Vector<ushort> SubtractHighNarrowingEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingEven_vtu64_vtu64")]
        public static extern Vector<uint> SubtractHighNarrowingEven(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingEven_vtu16_vtu16")]
        public static extern Vector<byte> SubtractHighNarrowingEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingOdd_vtu8_vtu16_vtu16")]
        public static extern Vector<byte> SubtractHighNarrowingOdd(Vector<byte> even, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingOdd_vti32_vti64_vti64")]
        public static extern Vector<int> SubtractHighNarrowingOdd(Vector<int> even, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingOdd_vti8_vti16_vti16")]
        public static extern Vector<sbyte> SubtractHighNarrowingOdd(Vector<sbyte> even, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingOdd_vti16_vti32_vti32")]
        public static extern Vector<short> SubtractHighNarrowingOdd(Vector<short> even, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingOdd_vtu32_vtu64_vtu64")]
        public static extern Vector<uint> SubtractHighNarrowingOdd(Vector<uint> even, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractHighNarrowingOdd_vtu16_vtu32_vtu32")]
        public static extern Vector<ushort> SubtractHighNarrowingOdd(Vector<ushort> even, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingEven_vti32_vti32")]
        public static extern Vector<short> SubtractRoundedHighNarrowingEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingEven_vti64_vti64")]
        public static extern Vector<int> SubtractRoundedHighNarrowingEven(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingEven_vti16_vti16")]
        public static extern Vector<sbyte> SubtractRoundedHighNarrowingEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingEven_vtu32_vtu32")]
        public static extern Vector<ushort> SubtractRoundedHighNarrowingEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingEven_vtu64_vtu64")]
        public static extern Vector<uint> SubtractRoundedHighNarrowingEven(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingEven_vtu16_vtu16")]
        public static extern Vector<byte> SubtractRoundedHighNarrowingEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingOdd_vtu8_vtu16_vtu16")]
        public static extern Vector<byte> SubtractRoundedHighNarrowingOdd(Vector<byte> even, Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingOdd_vti32_vti64_vti64")]
        public static extern Vector<int> SubtractRoundedHighNarrowingOdd(Vector<int> even, Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingOdd_vti8_vti16_vti16")]
        public static extern Vector<sbyte> SubtractRoundedHighNarrowingOdd(Vector<sbyte> even, Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingOdd_vti16_vti32_vti32")]
        public static extern Vector<short> SubtractRoundedHighNarrowingOdd(Vector<short> even, Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingOdd_vtu32_vtu64_vtu64")]
        public static extern Vector<uint> SubtractRoundedHighNarrowingOdd(Vector<uint> even, Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractRoundedHighNarrowingOdd_vtu16_vtu32_vtu32")]
        public static extern Vector<ushort> SubtractRoundedHighNarrowingOdd(Vector<ushort> even, Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vtu8_vtu8")]
        public static new extern Vector<byte> SubtractSaturate(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vti32_vti32")]
        public static new extern Vector<int> SubtractSaturate(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vti64_vti64")]
        public static new extern Vector<long> SubtractSaturate(Vector<long> left, Vector<long> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vti8_vti8")]
        public static new extern Vector<sbyte> SubtractSaturate(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vti16_vti16")]
        public static new extern Vector<short> SubtractSaturate(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vtu32_vtu32")]
        public static new extern Vector<uint> SubtractSaturate(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vtu64_vtu64")]
        public static new extern Vector<ulong> SubtractSaturate(Vector<ulong> left, Vector<ulong> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractSaturate_vtu16_vtu16")]
        public static new extern Vector<ushort> SubtractSaturate(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vtu8_vtu8")]
        public static extern Vector<ushort> SubtractWideningEven(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vti32_vti32")]
        public static extern Vector<long> SubtractWideningEven(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vti32_vti16")]
        public static extern Vector<int> SubtractWideningEven(Vector<int> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vti64_vti32")]
        public static extern Vector<long> SubtractWideningEven(Vector<long> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vti8_vti8")]
        public static extern Vector<short> SubtractWideningEven(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vti16_vti8")]
        public static extern Vector<short> SubtractWideningEven(Vector<short> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vti16_vti16")]
        public static extern Vector<int> SubtractWideningEven(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vtu32_vtu32")]
        public static extern Vector<ulong> SubtractWideningEven(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vtu32_vtu16")]
        public static extern Vector<uint> SubtractWideningEven(Vector<uint> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vtu64_vtu32")]
        public static extern Vector<ulong> SubtractWideningEven(Vector<ulong> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vtu16_vtu8")]
        public static extern Vector<ushort> SubtractWideningEven(Vector<ushort> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEven_vtu16_vtu16")]
        public static extern Vector<uint> SubtractWideningEven(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEvenOdd_vti32_vti32")]
        public static extern Vector<long> SubtractWideningEvenOdd(Vector<int> leftEven, Vector<int> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEvenOdd_vti8_vti8")]
        public static extern Vector<short> SubtractWideningEvenOdd(Vector<sbyte> leftEven, Vector<sbyte> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningEvenOdd_vti16_vti16")]
        public static extern Vector<int> SubtractWideningEvenOdd(Vector<short> leftEven, Vector<short> rightOdd);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vtu8_vtu8")]
        public static extern Vector<ushort> SubtractWideningOdd(Vector<byte> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vti32_vti32")]
        public static extern Vector<long> SubtractWideningOdd(Vector<int> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vti32_vti16")]
        public static extern Vector<int> SubtractWideningOdd(Vector<int> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vti64_vti32")]
        public static extern Vector<long> SubtractWideningOdd(Vector<long> left, Vector<int> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vti8_vti8")]
        public static extern Vector<short> SubtractWideningOdd(Vector<sbyte> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vti16_vti8")]
        public static extern Vector<short> SubtractWideningOdd(Vector<short> left, Vector<sbyte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vti16_vti16")]
        public static extern Vector<int> SubtractWideningOdd(Vector<short> left, Vector<short> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vtu32_vtu32")]
        public static extern Vector<ulong> SubtractWideningOdd(Vector<uint> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vtu32_vtu16")]
        public static extern Vector<uint> SubtractWideningOdd(Vector<uint> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vtu64_vtu32")]
        public static extern Vector<ulong> SubtractWideningOdd(Vector<ulong> left, Vector<uint> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vtu16_vtu8")]
        public static extern Vector<ushort> SubtractWideningOdd(Vector<ushort> left, Vector<byte> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOdd_vtu16_vtu16")]
        public static extern Vector<uint> SubtractWideningOdd(Vector<ushort> left, Vector<ushort> right);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOddEven_vti32_vti32")]
        public static extern Vector<long> SubtractWideningOddEven(Vector<int> leftOdd, Vector<int> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOddEven_vti8_vti8")]
        public static extern Vector<short> SubtractWideningOddEven(Vector<sbyte> leftOdd, Vector<sbyte> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_SubtractWideningOddEven_vti16_vti16")]
        public static extern Vector<int> SubtractWideningOddEven(Vector<short> leftOdd, Vector<short> rightEven);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> VectorTableLookupExtension(Vector<byte> defaultValues, Vector<byte> data, Vector<byte> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vtf64_vtf64_vtu64")]
        public static extern Vector<double> VectorTableLookupExtension(Vector<double> defaultValues, Vector<double> data, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vtf32_vtf32_vtu32")]
        public static extern Vector<float> VectorTableLookupExtension(Vector<float> defaultValues, Vector<float> data, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vti32_vti32_vtu32")]
        public static extern Vector<int> VectorTableLookupExtension(Vector<int> defaultValues, Vector<int> data, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vti64_vti64_vtu64")]
        public static extern Vector<long> VectorTableLookupExtension(Vector<long> defaultValues, Vector<long> data, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vti8_vti8_vtu8")]
        public static extern Vector<sbyte> VectorTableLookupExtension(Vector<sbyte> defaultValues, Vector<sbyte> data, Vector<byte> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vti16_vti16_vtu16")]
        public static extern Vector<short> VectorTableLookupExtension(Vector<short> defaultValues, Vector<short> data, Vector<ushort> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> VectorTableLookupExtension(Vector<uint> defaultValues, Vector<uint> data, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> VectorTableLookupExtension(Vector<ulong> defaultValues, Vector<ulong> data, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookupExtension_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> VectorTableLookupExtension(Vector<ushort> defaultValues, Vector<ushort> data, Vector<ushort> indices);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vtu8_vtu8_vtu8")]
        public static extern Vector<byte> Xor(Vector<byte> value1, Vector<byte> value2, Vector<byte> value3);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vti32_vti32_vti32")]
        public static extern Vector<int> Xor(Vector<int> value1, Vector<int> value2, Vector<int> value3);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vti64_vti64_vti64")]
        public static extern Vector<long> Xor(Vector<long> value1, Vector<long> value2, Vector<long> value3);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vti8_vti8_vti8")]
        public static extern Vector<sbyte> Xor(Vector<sbyte> value1, Vector<sbyte> value2, Vector<sbyte> value3);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vti16_vti16_vti16")]
        public static extern Vector<short> Xor(Vector<short> value1, Vector<short> value2, Vector<short> value3);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vtu32_vtu32_vtu32")]
        public static extern Vector<uint> Xor(Vector<uint> value1, Vector<uint> value2, Vector<uint> value3);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vtu64_vtu64_vtu64")]
        public static extern Vector<ulong> Xor(Vector<ulong> value1, Vector<ulong> value2, Vector<ulong> value3);

        [CS2X.Native("cs2x_arm_Sve2_Xor_vtu16_vtu16_vtu16")]
        public static extern Vector<ushort> Xor(Vector<ushort> value1, Vector<ushort> value2, Vector<ushort> value3);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vtu8_vtu8_i32")]
        private static extern Vector<byte> AddRotateComplex128(Vector<byte> left, Vector<byte> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vti32_vti32_i32")]
        private static extern Vector<int> AddRotateComplex128(Vector<int> left, Vector<int> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vti64_vti64_i32")]
        private static extern Vector<long> AddRotateComplex128(Vector<long> left, Vector<long> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vti8_vti8_i32")]
        private static extern Vector<sbyte> AddRotateComplex128(Vector<sbyte> left, Vector<sbyte> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vti16_vti16_i32")]
        private static extern Vector<short> AddRotateComplex128(Vector<short> left, Vector<short> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vtu32_vtu32_i32")]
        private static extern Vector<uint> AddRotateComplex128(Vector<uint> left, Vector<uint> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> AddRotateComplex128(Vector<ulong> left, Vector<ulong> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddRotateComplex128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> AddRotateComplex128(Vector<ushort> left, Vector<ushort> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturateRotateComplex128_vti32_vti32_i32")]
        private static extern Vector<int> AddSaturateRotateComplex128(Vector<int> left, Vector<int> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturateRotateComplex128_vti64_vti64_i32")]
        private static extern Vector<long> AddSaturateRotateComplex128(Vector<long> left, Vector<long> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturateRotateComplex128_vti8_vti8_i32")]
        private static extern Vector<sbyte> AddSaturateRotateComplex128(Vector<sbyte> left, Vector<sbyte> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_AddSaturateRotateComplex128_vti16_vti16_i32")]
        private static extern Vector<short> AddSaturateRotateComplex128(Vector<short> left, Vector<short> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_DotProductRotateComplex128_vti32_vti8_vti8_i32")]
        private static extern Vector<int> DotProductRotateComplex128(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_DotProductRotateComplex128_vti64_vti16_vti16_i32")]
        private static extern Vector<long> DotProductRotateComplex128(Vector<long> addend, Vector<short> left, Vector<short> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_DotProductRotateComplexBySelectedIndex128_vti32_vti8_vti8_i32_i32")]
        private static extern Vector<int> DotProductRotateComplexBySelectedIndex128(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_DotProductRotateComplexBySelectedIndex128_vti64_vti16_vti16_i32_i32")]
        private static extern Vector<long> DotProductRotateComplexBySelectedIndex128(Vector<long> addend, Vector<short> left, Vector<short> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddBySelectedScalar128_vti32_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyAddBySelectedScalar128(Vector<int> addend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddBySelectedScalar128_vti64_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyAddBySelectedScalar128(Vector<long> addend, Vector<long> left, Vector<long> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddBySelectedScalar128_vti16_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyAddBySelectedScalar128(Vector<short> addend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddBySelectedScalar128_vtu32_vtu32_vtu32_i32")]
        private static extern Vector<uint> MultiplyAddBySelectedScalar128(Vector<uint> addend, Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddBySelectedScalar128_vtu64_vtu64_vtu64_i32")]
        private static extern Vector<ulong> MultiplyAddBySelectedScalar128(Vector<ulong> addend, Vector<ulong> left, Vector<ulong> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddBySelectedScalar128_vtu16_vtu16_vtu16_i32")]
        private static extern Vector<ushort> MultiplyAddBySelectedScalar128(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vtu8_vtu8_vtu8_i32")]
        private static extern Vector<byte> MultiplyAddRotateComplex128(Vector<byte> addend, Vector<byte> left, Vector<byte> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vti32_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyAddRotateComplex128(Vector<int> addend, Vector<int> left, Vector<int> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vti64_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyAddRotateComplex128(Vector<long> addend, Vector<long> left, Vector<long> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vti8_vti8_vti8_i32")]
        private static extern Vector<sbyte> MultiplyAddRotateComplex128(Vector<sbyte> addend, Vector<sbyte> left, Vector<sbyte> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vti16_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyAddRotateComplex128(Vector<short> addend, Vector<short> left, Vector<short> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vtu32_vtu32_vtu32_i32")]
        private static extern Vector<uint> MultiplyAddRotateComplex128(Vector<uint> addend, Vector<uint> left, Vector<uint> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vtu64_vtu64_vtu64_i32")]
        private static extern Vector<ulong> MultiplyAddRotateComplex128(Vector<ulong> addend, Vector<ulong> left, Vector<ulong> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplex128_vtu16_vtu16_vtu16_i32")]
        private static extern Vector<ushort> MultiplyAddRotateComplex128(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplexBySelectedScalar128_vti32_vti32_vti32_i32_i32")]
        private static extern Vector<int> MultiplyAddRotateComplexBySelectedScalar128(Vector<int> addend, Vector<int> left, Vector<int> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplexBySelectedScalar128_vti16_vti16_vti16_i32_i32")]
        private static extern Vector<short> MultiplyAddRotateComplexBySelectedScalar128(Vector<short> addend, Vector<short> left, Vector<short> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplexBySelectedScalar128_vtu32_vtu32_vtu32_i32_i32")]
        private static extern Vector<uint> MultiplyAddRotateComplexBySelectedScalar128(Vector<uint> addend, Vector<uint> left, Vector<uint> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRotateComplexBySelectedScalar128_vtu16_vtu16_vtu16_i32_i32")]
        private static extern Vector<ushort> MultiplyAddRotateComplexBySelectedScalar128(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRoundedDoublingSaturateHighRotateComplex128_vti32_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyAddRoundedDoublingSaturateHighRotateComplex128(Vector<int> addend, Vector<int> left, Vector<int> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRoundedDoublingSaturateHighRotateComplex128_vti64_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyAddRoundedDoublingSaturateHighRotateComplex128(Vector<long> addend, Vector<long> left, Vector<long> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRoundedDoublingSaturateHighRotateComplex128_vti8_vti8_vti8_i32")]
        private static extern Vector<sbyte> MultiplyAddRoundedDoublingSaturateHighRotateComplex128(Vector<sbyte> addend, Vector<sbyte> left, Vector<sbyte> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRoundedDoublingSaturateHighRotateComplex128_vti16_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyAddRoundedDoublingSaturateHighRotateComplex128(Vector<short> addend, Vector<short> left, Vector<short> right, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar128_vti32_vti32_vti32_i32_i32")]
        private static extern Vector<int> MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar128(Vector<int> addend, Vector<int> left, Vector<int> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar128_vti16_vti16_vti16_i32_i32")]
        private static extern Vector<short> MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar128(Vector<short> addend, Vector<short> left, Vector<short> right, int rightIndex, int rotation);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalar128_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyBySelectedScalar128(Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalar128_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyBySelectedScalar128(Vector<long> left, Vector<long> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalar128_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyBySelectedScalar128(Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalar128_vtu32_vtu32_i32")]
        private static extern Vector<uint> MultiplyBySelectedScalar128(Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalar128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> MultiplyBySelectedScalar128(Vector<ulong> left, Vector<ulong> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalar128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> MultiplyBySelectedScalar128(Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEven128_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyBySelectedScalarWideningEven128(Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEven128_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyBySelectedScalarWideningEven128(Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEven128_vtu32_vtu32_i32")]
        private static extern Vector<ulong> MultiplyBySelectedScalarWideningEven128(Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEven128_vtu16_vtu16_i32")]
        private static extern Vector<uint> MultiplyBySelectedScalarWideningEven128(Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndAdd128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyBySelectedScalarWideningEvenAndAdd128(Vector<int> addend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndAdd128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyBySelectedScalarWideningEvenAndAdd128(Vector<long> addend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndAdd128_vtu32_vtu16_vtu16_i32")]
        private static extern Vector<uint> MultiplyBySelectedScalarWideningEvenAndAdd128(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndAdd128_vtu64_vtu32_vtu32_i32")]
        private static extern Vector<ulong> MultiplyBySelectedScalarWideningEvenAndAdd128(Vector<ulong> addend, Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndSubtract128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyBySelectedScalarWideningEvenAndSubtract128(Vector<int> minuend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndSubtract128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyBySelectedScalarWideningEvenAndSubtract128(Vector<long> minuend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndSubtract128_vtu32_vtu16_vtu16_i32")]
        private static extern Vector<uint> MultiplyBySelectedScalarWideningEvenAndSubtract128(Vector<uint> minuend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningEvenAndSubtract128_vtu64_vtu32_vtu32_i32")]
        private static extern Vector<ulong> MultiplyBySelectedScalarWideningEvenAndSubtract128(Vector<ulong> minuend, Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOdd128_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyBySelectedScalarWideningOdd128(Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOdd128_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyBySelectedScalarWideningOdd128(Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOdd128_vtu32_vtu32_i32")]
        private static extern Vector<ulong> MultiplyBySelectedScalarWideningOdd128(Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOdd128_vtu16_vtu16_i32")]
        private static extern Vector<uint> MultiplyBySelectedScalarWideningOdd128(Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndAdd128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyBySelectedScalarWideningOddAndAdd128(Vector<int> addend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndAdd128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyBySelectedScalarWideningOddAndAdd128(Vector<long> addend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndAdd128_vtu32_vtu16_vtu16_i32")]
        private static extern Vector<uint> MultiplyBySelectedScalarWideningOddAndAdd128(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndAdd128_vtu64_vtu32_vtu32_i32")]
        private static extern Vector<ulong> MultiplyBySelectedScalarWideningOddAndAdd128(Vector<ulong> addend, Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndSubtract128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyBySelectedScalarWideningOddAndSubtract128(Vector<int> minuend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndSubtract128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyBySelectedScalarWideningOddAndSubtract128(Vector<long> minuend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndSubtract128_vtu32_vtu16_vtu16_i32")]
        private static extern Vector<uint> MultiplyBySelectedScalarWideningOddAndSubtract128(Vector<uint> minuend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyBySelectedScalarWideningOddAndSubtract128_vtu64_vtu32_vtu32_i32")]
        private static extern Vector<ulong> MultiplyBySelectedScalarWideningOddAndSubtract128(Vector<ulong> minuend, Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingBySelectedScalarSaturateHigh128_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyDoublingBySelectedScalarSaturateHigh128(Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingBySelectedScalarSaturateHigh128_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyDoublingBySelectedScalarSaturateHigh128(Vector<long> left, Vector<long> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingBySelectedScalarSaturateHigh128_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyDoublingBySelectedScalarSaturateHigh128(Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven128(Vector<int> addend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven128(Vector<long> addend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd128(Vector<int> addend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd128(Vector<long> addend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven128(Vector<int> minuend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven128(Vector<long> minuend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd128_vti32_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd128(Vector<int> minuend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd128_vti64_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd128(Vector<long> minuend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateEvenBySelectedScalar128_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyDoublingWideningSaturateEvenBySelectedScalar128(Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateEvenBySelectedScalar128_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyDoublingWideningSaturateEvenBySelectedScalar128(Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateOddBySelectedScalar128_vti32_vti32_i32")]
        private static extern Vector<long> MultiplyDoublingWideningSaturateOddBySelectedScalar128(Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyDoublingWideningSaturateOddBySelectedScalar128_vti16_vti16_i32")]
        private static extern Vector<int> MultiplyDoublingWideningSaturateOddBySelectedScalar128(Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingBySelectedScalarSaturateHigh128_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyRoundedDoublingBySelectedScalarSaturateHigh128(Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingBySelectedScalarSaturateHigh128_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyRoundedDoublingBySelectedScalarSaturateHigh128(Vector<long> left, Vector<long> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingBySelectedScalarSaturateHigh128_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyRoundedDoublingBySelectedScalarSaturateHigh128(Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128_vti32_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128(Vector<int> addend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128_vti64_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128(Vector<long> addend, Vector<long> left, Vector<long> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128_vti16_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128(Vector<short> addend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128_vti32_vti32_vti32_i32")]
        private static extern Vector<int> MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128(Vector<int> minuend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128_vti64_vti64_vti64_i32")]
        private static extern Vector<long> MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128(Vector<long> minuend, Vector<long> left, Vector<long> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128_vti16_vti16_vti16_i32")]
        private static extern Vector<short> MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128(Vector<short> minuend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplySubtractBySelectedScalar128_vti32_vti32_vti32_i32")]
        private static extern Vector<int> MultiplySubtractBySelectedScalar128(Vector<int> minuend, Vector<int> left, Vector<int> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplySubtractBySelectedScalar128_vti64_vti64_vti64_i32")]
        private static extern Vector<long> MultiplySubtractBySelectedScalar128(Vector<long> minuend, Vector<long> left, Vector<long> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplySubtractBySelectedScalar128_vti16_vti16_vti16_i32")]
        private static extern Vector<short> MultiplySubtractBySelectedScalar128(Vector<short> minuend, Vector<short> left, Vector<short> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplySubtractBySelectedScalar128_vtu32_vtu32_vtu32_i32")]
        private static extern Vector<uint> MultiplySubtractBySelectedScalar128(Vector<uint> minuend, Vector<uint> left, Vector<uint> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplySubtractBySelectedScalar128_vtu64_vtu64_vtu64_i32")]
        private static extern Vector<ulong> MultiplySubtractBySelectedScalar128(Vector<ulong> minuend, Vector<ulong> left, Vector<ulong> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_MultiplySubtractBySelectedScalar128_vtu16_vtu16_vtu16_i32")]
        private static extern Vector<ushort> MultiplySubtractBySelectedScalar128(Vector<ushort> minuend, Vector<ushort> left, Vector<ushort> right, int rightIndex);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vtu8_vtu8_i32")]
        private static extern Vector<byte> ShiftLeftAndInsert128(Vector<byte> left, Vector<byte> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vti32_vti32_i32")]
        private static extern Vector<int> ShiftLeftAndInsert128(Vector<int> left, Vector<int> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vti64_vti64_i32")]
        private static extern Vector<long> ShiftLeftAndInsert128(Vector<long> left, Vector<long> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vti8_vti8_i32")]
        private static extern Vector<sbyte> ShiftLeftAndInsert128(Vector<sbyte> left, Vector<sbyte> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vti16_vti16_i32")]
        private static extern Vector<short> ShiftLeftAndInsert128(Vector<short> left, Vector<short> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vtu32_vtu32_i32")]
        private static extern Vector<uint> ShiftLeftAndInsert128(Vector<uint> left, Vector<uint> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> ShiftLeftAndInsert128(Vector<ulong> left, Vector<ulong> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftAndInsert128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> ShiftLeftAndInsert128(Vector<ushort> left, Vector<ushort> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturateUnsigned128_vti32_i32")]
        private static extern Vector<uint> ShiftLeftLogicalSaturateUnsigned128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturateUnsigned128_vti64_i32")]
        private static extern Vector<ulong> ShiftLeftLogicalSaturateUnsigned128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturateUnsigned128_vti8_i32")]
        private static extern Vector<byte> ShiftLeftLogicalSaturateUnsigned128(Vector<sbyte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalSaturateUnsigned128_vti16_i32")]
        private static extern Vector<ushort> ShiftLeftLogicalSaturateUnsigned128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningEven128_vtu8_i32")]
        private static extern Vector<ushort> ShiftLeftLogicalWideningEven128(Vector<byte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningEven128_vti32_i32")]
        private static extern Vector<long> ShiftLeftLogicalWideningEven128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningEven128_vti8_i32")]
        private static extern Vector<short> ShiftLeftLogicalWideningEven128(Vector<sbyte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningEven128_vti16_i32")]
        private static extern Vector<int> ShiftLeftLogicalWideningEven128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningEven128_vtu32_i32")]
        private static extern Vector<ulong> ShiftLeftLogicalWideningEven128(Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningEven128_vtu16_i32")]
        private static extern Vector<uint> ShiftLeftLogicalWideningEven128(Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningOdd128_vtu8_i32")]
        private static extern Vector<ushort> ShiftLeftLogicalWideningOdd128(Vector<byte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningOdd128_vti32_i32")]
        private static extern Vector<long> ShiftLeftLogicalWideningOdd128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningOdd128_vti8_i32")]
        private static extern Vector<short> ShiftLeftLogicalWideningOdd128(Vector<sbyte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningOdd128_vti16_i32")]
        private static extern Vector<int> ShiftLeftLogicalWideningOdd128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningOdd128_vtu32_i32")]
        private static extern Vector<ulong> ShiftLeftLogicalWideningOdd128(Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftLeftLogicalWideningOdd128_vtu16_i32")]
        private static extern Vector<uint> ShiftLeftLogicalWideningOdd128(Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vtu8_vtu8_i32")]
        private static extern Vector<byte> ShiftRightAndInsert128(Vector<byte> left, Vector<byte> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vti32_vti32_i32")]
        private static extern Vector<int> ShiftRightAndInsert128(Vector<int> left, Vector<int> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vti64_vti64_i32")]
        private static extern Vector<long> ShiftRightAndInsert128(Vector<long> left, Vector<long> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vti8_vti8_i32")]
        private static extern Vector<sbyte> ShiftRightAndInsert128(Vector<sbyte> left, Vector<sbyte> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vti16_vti16_i32")]
        private static extern Vector<short> ShiftRightAndInsert128(Vector<short> left, Vector<short> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vtu32_vtu32_i32")]
        private static extern Vector<uint> ShiftRightAndInsert128(Vector<uint> left, Vector<uint> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> ShiftRightAndInsert128(Vector<ulong> left, Vector<ulong> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightAndInsert128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> ShiftRightAndInsert128(Vector<ushort> left, Vector<ushort> right, int shift);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticAdd128_vti32_vti32_i32")]
        private static extern Vector<int> ShiftRightArithmeticAdd128(Vector<int> addend, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticAdd128_vti64_vti64_i32")]
        private static extern Vector<long> ShiftRightArithmeticAdd128(Vector<long> addend, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticAdd128_vti8_vti8_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticAdd128(Vector<sbyte> addend, Vector<sbyte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticAdd128_vti16_vti16_i32")]
        private static extern Vector<short> ShiftRightArithmeticAdd128(Vector<short> addend, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateEven128_vti32_i32")]
        private static extern Vector<short> ShiftRightArithmeticNarrowingSaturateEven128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateEven128_vti64_i32")]
        private static extern Vector<int> ShiftRightArithmeticNarrowingSaturateEven128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateEven128_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticNarrowingSaturateEven128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateOdd128_vti32_vti64_i32")]
        private static extern Vector<int> ShiftRightArithmeticNarrowingSaturateOdd128(Vector<int> even, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateOdd128_vti8_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticNarrowingSaturateOdd128(Vector<sbyte> even, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateOdd128_vti16_vti32_i32")]
        private static extern Vector<short> ShiftRightArithmeticNarrowingSaturateOdd128(Vector<short> even, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateUnsignedEven128_vti32_i32")]
        private static extern Vector<ushort> ShiftRightArithmeticNarrowingSaturateUnsignedEven128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateUnsignedEven128_vti64_i32")]
        private static extern Vector<uint> ShiftRightArithmeticNarrowingSaturateUnsignedEven128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateUnsignedEven128_vti16_i32")]
        private static extern Vector<byte> ShiftRightArithmeticNarrowingSaturateUnsignedEven128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateUnsignedOdd128_vtu8_vti16_i32")]
        private static extern Vector<byte> ShiftRightArithmeticNarrowingSaturateUnsignedOdd128(Vector<byte> even, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateUnsignedOdd128_vtu32_vti64_i32")]
        private static extern Vector<uint> ShiftRightArithmeticNarrowingSaturateUnsignedOdd128(Vector<uint> even, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticNarrowingSaturateUnsignedOdd128_vtu16_vti32_i32")]
        private static extern Vector<ushort> ShiftRightArithmeticNarrowingSaturateUnsignedOdd128(Vector<ushort> even, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRounded128_vti32_i32")]
        private static extern Vector<int> ShiftRightArithmeticRounded128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRounded128_vti64_i32")]
        private static extern Vector<long> ShiftRightArithmeticRounded128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRounded128_vti8_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticRounded128(Vector<sbyte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRounded128_vti16_i32")]
        private static extern Vector<short> ShiftRightArithmeticRounded128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedAdd128_vti32_vti32_i32")]
        private static extern Vector<int> ShiftRightArithmeticRoundedAdd128(Vector<int> addend, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedAdd128_vti64_vti64_i32")]
        private static extern Vector<long> ShiftRightArithmeticRoundedAdd128(Vector<long> addend, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedAdd128_vti8_vti8_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticRoundedAdd128(Vector<sbyte> addend, Vector<sbyte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedAdd128_vti16_vti16_i32")]
        private static extern Vector<short> ShiftRightArithmeticRoundedAdd128(Vector<short> addend, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateEven128_vti32_i32")]
        private static extern Vector<short> ShiftRightArithmeticRoundedNarrowingSaturateEven128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateEven128_vti64_i32")]
        private static extern Vector<int> ShiftRightArithmeticRoundedNarrowingSaturateEven128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateEven128_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticRoundedNarrowingSaturateEven128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateOdd128_vti32_vti64_i32")]
        private static extern Vector<int> ShiftRightArithmeticRoundedNarrowingSaturateOdd128(Vector<int> even, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateOdd128_vti8_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightArithmeticRoundedNarrowingSaturateOdd128(Vector<sbyte> even, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateOdd128_vti16_vti32_i32")]
        private static extern Vector<short> ShiftRightArithmeticRoundedNarrowingSaturateOdd128(Vector<short> even, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128_vti32_i32")]
        private static extern Vector<ushort> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128_vti64_i32")]
        private static extern Vector<uint> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128_vti16_i32")]
        private static extern Vector<byte> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128_vtu8_vti16_i32")]
        private static extern Vector<byte> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128(Vector<byte> even, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128_vtu32_vti64_i32")]
        private static extern Vector<uint> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128(Vector<uint> even, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128_vtu16_vti32_i32")]
        private static extern Vector<ushort> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128(Vector<ushort> even, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalAdd128_vtu8_vtu8_i32")]
        private static extern Vector<byte> ShiftRightLogicalAdd128(Vector<byte> addend, Vector<byte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalAdd128_vtu32_vtu32_i32")]
        private static extern Vector<uint> ShiftRightLogicalAdd128(Vector<uint> addend, Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalAdd128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> ShiftRightLogicalAdd128(Vector<ulong> addend, Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalAdd128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> ShiftRightLogicalAdd128(Vector<ushort> addend, Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingEven128_vti32_i32")]
        private static extern Vector<short> ShiftRightLogicalNarrowingEven128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingEven128_vti64_i32")]
        private static extern Vector<int> ShiftRightLogicalNarrowingEven128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingEven128_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightLogicalNarrowingEven128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingEven128_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalNarrowingEven128(Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingEven128_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalNarrowingEven128(Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingEven128_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalNarrowingEven128(Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingOdd128_vtu8_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalNarrowingOdd128(Vector<byte> even, Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingOdd128_vti32_vti64_i32")]
        private static extern Vector<int> ShiftRightLogicalNarrowingOdd128(Vector<int> even, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingOdd128_vti8_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightLogicalNarrowingOdd128(Vector<sbyte> even, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingOdd128_vti16_vti32_i32")]
        private static extern Vector<short> ShiftRightLogicalNarrowingOdd128(Vector<short> even, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingOdd128_vtu32_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalNarrowingOdd128(Vector<uint> even, Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingOdd128_vtu16_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalNarrowingOdd128(Vector<ushort> even, Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingSaturateEven128_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalNarrowingSaturateEven128(Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingSaturateEven128_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalNarrowingSaturateEven128(Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingSaturateEven128_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalNarrowingSaturateEven128(Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingSaturateOdd128_vtu8_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalNarrowingSaturateOdd128(Vector<byte> even, Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingSaturateOdd128_vtu32_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalNarrowingSaturateOdd128(Vector<uint> even, Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalNarrowingSaturateOdd128_vtu16_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalNarrowingSaturateOdd128(Vector<ushort> even, Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRounded128_vtu8_i32")]
        private static extern Vector<byte> ShiftRightLogicalRounded128(Vector<byte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRounded128_vtu32_i32")]
        private static extern Vector<uint> ShiftRightLogicalRounded128(Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRounded128_vtu64_i32")]
        private static extern Vector<ulong> ShiftRightLogicalRounded128(Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRounded128_vtu16_i32")]
        private static extern Vector<ushort> ShiftRightLogicalRounded128(Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedAdd128_vtu8_vtu8_i32")]
        private static extern Vector<byte> ShiftRightLogicalRoundedAdd128(Vector<byte> addend, Vector<byte> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedAdd128_vtu32_vtu32_i32")]
        private static extern Vector<uint> ShiftRightLogicalRoundedAdd128(Vector<uint> addend, Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedAdd128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> ShiftRightLogicalRoundedAdd128(Vector<ulong> addend, Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedAdd128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> ShiftRightLogicalRoundedAdd128(Vector<ushort> addend, Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingEven128_vti32_i32")]
        private static extern Vector<short> ShiftRightLogicalRoundedNarrowingEven128(Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingEven128_vti64_i32")]
        private static extern Vector<int> ShiftRightLogicalRoundedNarrowingEven128(Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingEven128_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightLogicalRoundedNarrowingEven128(Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingEven128_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalRoundedNarrowingEven128(Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingEven128_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalRoundedNarrowingEven128(Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingEven128_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalRoundedNarrowingEven128(Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingOdd128_vtu8_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalRoundedNarrowingOdd128(Vector<byte> even, Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingOdd128_vti32_vti64_i32")]
        private static extern Vector<int> ShiftRightLogicalRoundedNarrowingOdd128(Vector<int> even, Vector<long> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingOdd128_vti8_vti16_i32")]
        private static extern Vector<sbyte> ShiftRightLogicalRoundedNarrowingOdd128(Vector<sbyte> even, Vector<short> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingOdd128_vti16_vti32_i32")]
        private static extern Vector<short> ShiftRightLogicalRoundedNarrowingOdd128(Vector<short> even, Vector<int> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingOdd128_vtu32_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalRoundedNarrowingOdd128(Vector<uint> even, Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingOdd128_vtu16_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalRoundedNarrowingOdd128(Vector<ushort> even, Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingSaturateEven128_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalRoundedNarrowingSaturateEven128(Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingSaturateEven128_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalRoundedNarrowingSaturateEven128(Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingSaturateEven128_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalRoundedNarrowingSaturateEven128(Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingSaturateOdd128_vtu8_vtu16_i32")]
        private static extern Vector<byte> ShiftRightLogicalRoundedNarrowingSaturateOdd128(Vector<byte> even, Vector<ushort> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingSaturateOdd128_vtu32_vtu64_i32")]
        private static extern Vector<uint> ShiftRightLogicalRoundedNarrowingSaturateOdd128(Vector<uint> even, Vector<ulong> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_ShiftRightLogicalRoundedNarrowingSaturateOdd128_vtu16_vtu32_i32")]
        private static extern Vector<ushort> ShiftRightLogicalRoundedNarrowingSaturateOdd128(Vector<ushort> even, Vector<uint> value, int count);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vtu8_vtu8_vtu8")]
        private static extern Vector<byte> VectorTableLookup128(Vector<byte> data1, Vector<byte> data2, Vector<byte> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vtf64_vtf64_vtu64")]
        private static extern Vector<double> VectorTableLookup128(Vector<double> data1, Vector<double> data2, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vtf32_vtf32_vtu32")]
        private static extern Vector<float> VectorTableLookup128(Vector<float> data1, Vector<float> data2, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vti32_vti32_vtu32")]
        private static extern Vector<int> VectorTableLookup128(Vector<int> data1, Vector<int> data2, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vti64_vti64_vtu64")]
        private static extern Vector<long> VectorTableLookup128(Vector<long> data1, Vector<long> data2, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vti8_vti8_vtu8")]
        private static extern Vector<sbyte> VectorTableLookup128(Vector<sbyte> data1, Vector<sbyte> data2, Vector<byte> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vti16_vti16_vtu16")]
        private static extern Vector<short> VectorTableLookup128(Vector<short> data1, Vector<short> data2, Vector<ushort> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vtu32_vtu32_vtu32")]
        private static extern Vector<uint> VectorTableLookup128(Vector<uint> data1, Vector<uint> data2, Vector<uint> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vtu64_vtu64_vtu64")]
        private static extern Vector<ulong> VectorTableLookup128(Vector<ulong> data1, Vector<ulong> data2, Vector<ulong> indices);

        [CS2X.Native("cs2x_arm_Sve2_VectorTableLookup128_vtu16_vtu16_vtu16")]
        private static extern Vector<ushort> VectorTableLookup128(Vector<ushort> data1, Vector<ushort> data2, Vector<ushort> indices);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vtu8_vtu8_i32")]
        private static extern Vector<byte> XorRotateRight128(Vector<byte> left, Vector<byte> right, int count);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vti32_vti32_i32")]
        private static extern Vector<int> XorRotateRight128(Vector<int> left, Vector<int> right, int count);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vti64_vti64_i32")]
        private static extern Vector<long> XorRotateRight128(Vector<long> left, Vector<long> right, int count);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vti8_vti8_i32")]
        private static extern Vector<sbyte> XorRotateRight128(Vector<sbyte> left, Vector<sbyte> right, int count);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vti16_vti16_i32")]
        private static extern Vector<short> XorRotateRight128(Vector<short> left, Vector<short> right, int count);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vtu32_vtu32_i32")]
        private static extern Vector<uint> XorRotateRight128(Vector<uint> left, Vector<uint> right, int count);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vtu64_vtu64_i32")]
        private static extern Vector<ulong> XorRotateRight128(Vector<ulong> left, Vector<ulong> right, int count);

        [CS2X.Native("cs2x_arm_Sve2_XorRotateRight128_vtu16_vtu16_i32")]
        private static extern Vector<ushort> XorRotateRight128(Vector<ushort> left, Vector<ushort> right, int count);

        public static Vector<byte> AddRotateComplex(Vector<byte> left, Vector<byte> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<int> AddRotateComplex(Vector<int> left, Vector<int> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<long> AddRotateComplex(Vector<long> left, Vector<long> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<sbyte> AddRotateComplex(Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<short> AddRotateComplex(Vector<short> left, Vector<short> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<uint> AddRotateComplex(Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<ulong> AddRotateComplex(Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<ushort> AddRotateComplex(Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddRotateComplex128(left, right, rotation);
        }

        public static Vector<int> AddSaturateRotateComplex(Vector<int> left, Vector<int> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddSaturateRotateComplex128(left, right, rotation);
        }

        public static Vector<long> AddSaturateRotateComplex(Vector<long> left, Vector<long> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddSaturateRotateComplex128(left, right, rotation);
        }

        public static Vector<sbyte> AddSaturateRotateComplex(Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddSaturateRotateComplex128(left, right, rotation);
        }

        public static Vector<short> AddSaturateRotateComplex(Vector<short> left, Vector<short> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 1) throw new ArgumentOutOfRangeException("rotation");
            return AddSaturateRotateComplex128(left, right, rotation);
        }

        public static Vector<int> DotProductRotateComplex(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return DotProductRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<long> DotProductRotateComplex(Vector<long> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return DotProductRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<int> DotProductRotateComplexBySelectedIndex(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return DotProductRotateComplexBySelectedIndex128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<long> DotProductRotateComplexBySelectedIndex(Vector<long> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 0) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return DotProductRotateComplexBySelectedIndex128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<int> MultiplyAddBySelectedScalar(Vector<int> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyAddBySelectedScalar(Vector<long> addend, Vector<long> left, Vector<long> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<short> MultiplyAddBySelectedScalar(Vector<short> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<uint> MultiplyAddBySelectedScalar(Vector<uint> addend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyAddBySelectedScalar(Vector<ulong> addend, Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<ushort> MultiplyAddBySelectedScalar(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyAddBySelectedScalar128(addend, left, right, rightIndex);
        }

        public static Vector<byte> MultiplyAddRotateComplex(Vector<byte> addend, Vector<byte> left, Vector<byte> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<int> MultiplyAddRotateComplex(Vector<int> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<long> MultiplyAddRotateComplex(Vector<long> addend, Vector<long> left, Vector<long> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<sbyte> MultiplyAddRotateComplex(Vector<sbyte> addend, Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<short> MultiplyAddRotateComplex(Vector<short> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<uint> MultiplyAddRotateComplex(Vector<uint> addend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<ulong> MultiplyAddRotateComplex(Vector<ulong> addend, Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<ushort> MultiplyAddRotateComplex(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<int> MultiplyAddRotateComplexBySelectedScalar(Vector<int> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplexBySelectedScalar128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<short> MultiplyAddRotateComplexBySelectedScalar(Vector<short> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplexBySelectedScalar128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<uint> MultiplyAddRotateComplexBySelectedScalar(Vector<uint> addend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplexBySelectedScalar128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<ushort> MultiplyAddRotateComplexBySelectedScalar(Vector<ushort> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRotateComplexBySelectedScalar128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<int> MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<int> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRoundedDoublingSaturateHighRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<long> MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<long> addend, Vector<long> left, Vector<long> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRoundedDoublingSaturateHighRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<sbyte> MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<sbyte> addend, Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRoundedDoublingSaturateHighRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<short> MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<short> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rotation)
        {
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRoundedDoublingSaturateHighRotateComplex128(addend, left, right, rotation);
        }

        public static Vector<int> MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(Vector<int> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<short> MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(Vector<short> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex, [ConstantExpected] byte rotation)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            if (rotation > 3) throw new ArgumentOutOfRangeException("rotation");
            return MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar128(addend, left, right, rightIndex, rotation);
        }

        public static Vector<int> MultiplyBySelectedScalar(Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<long> MultiplyBySelectedScalar(Vector<long> left, Vector<long> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<short> MultiplyBySelectedScalar(Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<uint> MultiplyBySelectedScalar(Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyBySelectedScalar(Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<ushort> MultiplyBySelectedScalar(Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<long> MultiplyBySelectedScalarWideningEven(Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEven128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyBySelectedScalarWideningEven(Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEven128(left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyBySelectedScalarWideningEven(Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEven128(left, right, rightIndex);
        }

        public static Vector<uint> MultiplyBySelectedScalarWideningEven(Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEven128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyBySelectedScalarWideningEvenAndAdd(Vector<int> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyBySelectedScalarWideningEvenAndAdd(Vector<long> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<uint> MultiplyBySelectedScalarWideningEvenAndAdd(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyBySelectedScalarWideningEvenAndAdd(Vector<ulong> addend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<int> MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<int> minuend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<long> minuend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<uint> MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<uint> minuend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<ulong> minuend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningEvenAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyBySelectedScalarWideningOdd(Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOdd128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyBySelectedScalarWideningOdd(Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOdd128(left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyBySelectedScalarWideningOdd(Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOdd128(left, right, rightIndex);
        }

        public static Vector<uint> MultiplyBySelectedScalarWideningOdd(Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOdd128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyBySelectedScalarWideningOddAndAdd(Vector<int> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyBySelectedScalarWideningOddAndAdd(Vector<long> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<uint> MultiplyBySelectedScalarWideningOddAndAdd(Vector<uint> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyBySelectedScalarWideningOddAndAdd(Vector<ulong> addend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndAdd128(addend, left, right, rightIndex);
        }

        public static Vector<int> MultiplyBySelectedScalarWideningOddAndSubtract(Vector<int> minuend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyBySelectedScalarWideningOddAndSubtract(Vector<long> minuend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<uint> MultiplyBySelectedScalarWideningOddAndSubtract(Vector<uint> minuend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<ulong> MultiplyBySelectedScalarWideningOddAndSubtract(Vector<ulong> minuend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyBySelectedScalarWideningOddAndSubtract128(minuend, left, right, rightIndex);
        }

        public static Vector<int> MultiplyDoublingBySelectedScalarSaturateHigh(Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingBySelectedScalarSaturateHigh128(left, right, rightIndex);
        }

        public static Vector<long> MultiplyDoublingBySelectedScalarSaturateHigh(Vector<long> left, Vector<long> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingBySelectedScalarSaturateHigh128(left, right, rightIndex);
        }

        public static Vector<short> MultiplyDoublingBySelectedScalarSaturateHigh(Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingBySelectedScalarSaturateHigh128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(Vector<int> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven128(addend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(Vector<long> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven128(addend, left, right, rightIndex);
        }

        public static Vector<int> MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(Vector<int> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd128(addend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(Vector<long> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd128(addend, left, right, rightIndex);
        }

        public static Vector<int> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(Vector<int> minuend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(Vector<long> minuend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven128(minuend, left, right, rightIndex);
        }

        public static Vector<int> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(Vector<int> minuend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(Vector<long> minuend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyDoublingWideningSaturateEvenBySelectedScalar(Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningSaturateEvenBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyDoublingWideningSaturateEvenBySelectedScalar(Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningSaturateEvenBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<long> MultiplyDoublingWideningSaturateOddBySelectedScalar(Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningSaturateOddBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyDoublingWideningSaturateOddBySelectedScalar(Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyDoublingWideningSaturateOddBySelectedScalar128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingBySelectedScalarSaturateHigh128(left, right, rightIndex);
        }

        public static Vector<long> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector<long> left, Vector<long> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingBySelectedScalarSaturateHigh128(left, right, rightIndex);
        }

        public static Vector<short> MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingBySelectedScalarSaturateHigh128(left, right, rightIndex);
        }

        public static Vector<int> MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(Vector<int> addend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128(addend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(Vector<long> addend, Vector<long> left, Vector<long> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128(addend, left, right, rightIndex);
        }

        public static Vector<short> MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(Vector<short> addend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh128(addend, left, right, rightIndex);
        }

        public static Vector<int> MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(Vector<int> minuend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(Vector<long> minuend, Vector<long> left, Vector<long> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128(minuend, left, right, rightIndex);
        }

        public static Vector<short> MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(Vector<short> minuend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh128(minuend, left, right, rightIndex);
        }

        public static Vector<int> MultiplySubtractBySelectedScalar(Vector<int> minuend, Vector<int> left, Vector<int> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<long> MultiplySubtractBySelectedScalar(Vector<long> minuend, Vector<long> left, Vector<long> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<short> MultiplySubtractBySelectedScalar(Vector<short> minuend, Vector<short> left, Vector<short> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<uint> MultiplySubtractBySelectedScalar(Vector<uint> minuend, Vector<uint> left, Vector<uint> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 3) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<ulong> MultiplySubtractBySelectedScalar(Vector<ulong> minuend, Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 1) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<ushort> MultiplySubtractBySelectedScalar(Vector<ushort> minuend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex)
        {
            if (rightIndex > 7) throw new ArgumentOutOfRangeException("rightIndex");
            return MultiplySubtractBySelectedScalar128(minuend, left, right, rightIndex);
        }

        public static Vector<byte> ShiftLeftAndInsert(Vector<byte> left, Vector<byte> right, [ConstantExpected] byte shift)
        {
            if (shift > 7) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<int> ShiftLeftAndInsert(Vector<int> left, Vector<int> right, [ConstantExpected] byte shift)
        {
            if (shift > 31) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<long> ShiftLeftAndInsert(Vector<long> left, Vector<long> right, [ConstantExpected] byte shift)
        {
            if (shift > 63) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<sbyte> ShiftLeftAndInsert(Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte shift)
        {
            if (shift > 7) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<short> ShiftLeftAndInsert(Vector<short> left, Vector<short> right, [ConstantExpected] byte shift)
        {
            if (shift > 15) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<uint> ShiftLeftAndInsert(Vector<uint> left, Vector<uint> right, [ConstantExpected] byte shift)
        {
            if (shift > 31) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<ulong> ShiftLeftAndInsert(Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte shift)
        {
            if (shift > 63) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<ushort> ShiftLeftAndInsert(Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte shift)
        {
            if (shift > 15) throw new ArgumentOutOfRangeException("shift");
            return ShiftLeftAndInsert128(left, right, shift);
        }

        public static Vector<uint> ShiftLeftLogicalSaturateUnsigned(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count > 31) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalSaturateUnsigned128(value, count);
        }

        public static Vector<ulong> ShiftLeftLogicalSaturateUnsigned(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count > 63) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalSaturateUnsigned128(value, count);
        }

        public static Vector<byte> ShiftLeftLogicalSaturateUnsigned(Vector<sbyte> value, [ConstantExpected] byte count)
        {
            if (count > 7) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalSaturateUnsigned128(value, count);
        }

        public static Vector<ushort> ShiftLeftLogicalSaturateUnsigned(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count > 15) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalSaturateUnsigned128(value, count);
        }

        public static Vector<ushort> ShiftLeftLogicalWideningEven(Vector<byte> value, [ConstantExpected] byte count)
        {
            if (count > 7) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningEven128(value, count);
        }

        public static Vector<long> ShiftLeftLogicalWideningEven(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count > 31) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningEven128(value, count);
        }

        public static Vector<short> ShiftLeftLogicalWideningEven(Vector<sbyte> value, [ConstantExpected] byte count)
        {
            if (count > 7) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningEven128(value, count);
        }

        public static Vector<int> ShiftLeftLogicalWideningEven(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count > 15) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningEven128(value, count);
        }

        public static Vector<ulong> ShiftLeftLogicalWideningEven(Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count > 31) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningEven128(value, count);
        }

        public static Vector<uint> ShiftLeftLogicalWideningEven(Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count > 15) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningEven128(value, count);
        }

        public static Vector<ushort> ShiftLeftLogicalWideningOdd(Vector<byte> value, [ConstantExpected] byte count)
        {
            if (count > 7) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningOdd128(value, count);
        }

        public static Vector<long> ShiftLeftLogicalWideningOdd(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count > 31) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningOdd128(value, count);
        }

        public static Vector<short> ShiftLeftLogicalWideningOdd(Vector<sbyte> value, [ConstantExpected] byte count)
        {
            if (count > 7) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningOdd128(value, count);
        }

        public static Vector<int> ShiftLeftLogicalWideningOdd(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count > 15) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningOdd128(value, count);
        }

        public static Vector<ulong> ShiftLeftLogicalWideningOdd(Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count > 31) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningOdd128(value, count);
        }

        public static Vector<uint> ShiftLeftLogicalWideningOdd(Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count > 15) throw new ArgumentOutOfRangeException("count");
            return ShiftLeftLogicalWideningOdd128(value, count);
        }

        public static Vector<byte> ShiftRightAndInsert(Vector<byte> left, Vector<byte> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 8) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<int> ShiftRightAndInsert(Vector<int> left, Vector<int> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 32) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<long> ShiftRightAndInsert(Vector<long> left, Vector<long> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 64) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<sbyte> ShiftRightAndInsert(Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 8) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<short> ShiftRightAndInsert(Vector<short> left, Vector<short> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 16) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<uint> ShiftRightAndInsert(Vector<uint> left, Vector<uint> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 32) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<ulong> ShiftRightAndInsert(Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 64) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<ushort> ShiftRightAndInsert(Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte shift)
        {
            if (shift < 1 || shift > 16) throw new ArgumentOutOfRangeException("shift");
            return ShiftRightAndInsert128(left, right, shift);
        }

        public static Vector<int> ShiftRightArithmeticAdd(Vector<int> addend, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticAdd128(addend, value, count);
        }

        public static Vector<long> ShiftRightArithmeticAdd(Vector<long> addend, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticAdd128(addend, value, count);
        }

        public static Vector<sbyte> ShiftRightArithmeticAdd(Vector<sbyte> addend, Vector<sbyte> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticAdd128(addend, value, count);
        }

        public static Vector<short> ShiftRightArithmeticAdd(Vector<short> addend, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticAdd128(addend, value, count);
        }

        public static Vector<short> ShiftRightArithmeticNarrowingSaturateEven(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateEven128(value, count);
        }

        public static Vector<int> ShiftRightArithmeticNarrowingSaturateEven(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateEven128(value, count);
        }

        public static Vector<sbyte> ShiftRightArithmeticNarrowingSaturateEven(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateEven128(value, count);
        }

        public static Vector<int> ShiftRightArithmeticNarrowingSaturateOdd(Vector<int> even, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<sbyte> ShiftRightArithmeticNarrowingSaturateOdd(Vector<sbyte> even, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<short> ShiftRightArithmeticNarrowingSaturateOdd(Vector<short> even, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightArithmeticNarrowingSaturateUnsignedEven(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateUnsignedEven128(value, count);
        }

        public static Vector<uint> ShiftRightArithmeticNarrowingSaturateUnsignedEven(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateUnsignedEven128(value, count);
        }

        public static Vector<byte> ShiftRightArithmeticNarrowingSaturateUnsignedEven(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateUnsignedEven128(value, count);
        }

        public static Vector<byte> ShiftRightArithmeticNarrowingSaturateUnsignedOdd(Vector<byte> even, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateUnsignedOdd128(even, value, count);
        }

        public static Vector<uint> ShiftRightArithmeticNarrowingSaturateUnsignedOdd(Vector<uint> even, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateUnsignedOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightArithmeticNarrowingSaturateUnsignedOdd(Vector<ushort> even, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticNarrowingSaturateUnsignedOdd128(even, value, count);
        }

        public static Vector<int> ShiftRightArithmeticRounded(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRounded128(value, count);
        }

        public static Vector<long> ShiftRightArithmeticRounded(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRounded128(value, count);
        }

        public static Vector<sbyte> ShiftRightArithmeticRounded(Vector<sbyte> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRounded128(value, count);
        }

        public static Vector<short> ShiftRightArithmeticRounded(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRounded128(value, count);
        }

        public static Vector<int> ShiftRightArithmeticRoundedAdd(Vector<int> addend, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedAdd128(addend, value, count);
        }

        public static Vector<long> ShiftRightArithmeticRoundedAdd(Vector<long> addend, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedAdd128(addend, value, count);
        }

        public static Vector<sbyte> ShiftRightArithmeticRoundedAdd(Vector<sbyte> addend, Vector<sbyte> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedAdd128(addend, value, count);
        }

        public static Vector<short> ShiftRightArithmeticRoundedAdd(Vector<short> addend, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedAdd128(addend, value, count);
        }

        public static Vector<short> ShiftRightArithmeticRoundedNarrowingSaturateEven(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateEven128(value, count);
        }

        public static Vector<int> ShiftRightArithmeticRoundedNarrowingSaturateEven(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateEven128(value, count);
        }

        public static Vector<sbyte> ShiftRightArithmeticRoundedNarrowingSaturateEven(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateEven128(value, count);
        }

        public static Vector<int> ShiftRightArithmeticRoundedNarrowingSaturateOdd(Vector<int> even, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<sbyte> ShiftRightArithmeticRoundedNarrowingSaturateOdd(Vector<sbyte> even, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<short> ShiftRightArithmeticRoundedNarrowingSaturateOdd(Vector<short> even, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128(value, count);
        }

        public static Vector<uint> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128(value, count);
        }

        public static Vector<byte> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven128(value, count);
        }

        public static Vector<byte> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(Vector<byte> even, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128(even, value, count);
        }

        public static Vector<uint> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(Vector<uint> even, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(Vector<ushort> even, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd128(even, value, count);
        }

        public static Vector<byte> ShiftRightLogicalAdd(Vector<byte> addend, Vector<byte> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalAdd128(addend, value, count);
        }

        public static Vector<uint> ShiftRightLogicalAdd(Vector<uint> addend, Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalAdd128(addend, value, count);
        }

        public static Vector<ulong> ShiftRightLogicalAdd(Vector<ulong> addend, Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalAdd128(addend, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalAdd(Vector<ushort> addend, Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalAdd128(addend, value, count);
        }

        public static Vector<short> ShiftRightLogicalNarrowingEven(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingEven128(value, count);
        }

        public static Vector<int> ShiftRightLogicalNarrowingEven(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingEven128(value, count);
        }

        public static Vector<sbyte> ShiftRightLogicalNarrowingEven(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingEven128(value, count);
        }

        public static Vector<ushort> ShiftRightLogicalNarrowingEven(Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingEven128(value, count);
        }

        public static Vector<uint> ShiftRightLogicalNarrowingEven(Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalNarrowingEven(Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalNarrowingOdd(Vector<byte> even, Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingOdd128(even, value, count);
        }

        public static Vector<int> ShiftRightLogicalNarrowingOdd(Vector<int> even, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingOdd128(even, value, count);
        }

        public static Vector<sbyte> ShiftRightLogicalNarrowingOdd(Vector<sbyte> even, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingOdd128(even, value, count);
        }

        public static Vector<short> ShiftRightLogicalNarrowingOdd(Vector<short> even, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingOdd128(even, value, count);
        }

        public static Vector<uint> ShiftRightLogicalNarrowingOdd(Vector<uint> even, Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalNarrowingOdd(Vector<ushort> even, Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalNarrowingSaturateEven(Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingSaturateEven128(value, count);
        }

        public static Vector<uint> ShiftRightLogicalNarrowingSaturateEven(Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingSaturateEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalNarrowingSaturateEven(Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingSaturateEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalNarrowingSaturateOdd(Vector<byte> even, Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<uint> ShiftRightLogicalNarrowingSaturateOdd(Vector<uint> even, Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalNarrowingSaturateOdd(Vector<ushort> even, Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<byte> ShiftRightLogicalRounded(Vector<byte> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRounded128(value, count);
        }

        public static Vector<uint> ShiftRightLogicalRounded(Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRounded128(value, count);
        }

        public static Vector<ulong> ShiftRightLogicalRounded(Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRounded128(value, count);
        }

        public static Vector<ushort> ShiftRightLogicalRounded(Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRounded128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalRoundedAdd(Vector<byte> addend, Vector<byte> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedAdd128(addend, value, count);
        }

        public static Vector<uint> ShiftRightLogicalRoundedAdd(Vector<uint> addend, Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedAdd128(addend, value, count);
        }

        public static Vector<ulong> ShiftRightLogicalRoundedAdd(Vector<ulong> addend, Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedAdd128(addend, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalRoundedAdd(Vector<ushort> addend, Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedAdd128(addend, value, count);
        }

        public static Vector<short> ShiftRightLogicalRoundedNarrowingEven(Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingEven128(value, count);
        }

        public static Vector<int> ShiftRightLogicalRoundedNarrowingEven(Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingEven128(value, count);
        }

        public static Vector<sbyte> ShiftRightLogicalRoundedNarrowingEven(Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingEven128(value, count);
        }

        public static Vector<ushort> ShiftRightLogicalRoundedNarrowingEven(Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingEven128(value, count);
        }

        public static Vector<uint> ShiftRightLogicalRoundedNarrowingEven(Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalRoundedNarrowingEven(Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalRoundedNarrowingOdd(Vector<byte> even, Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingOdd128(even, value, count);
        }

        public static Vector<int> ShiftRightLogicalRoundedNarrowingOdd(Vector<int> even, Vector<long> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingOdd128(even, value, count);
        }

        public static Vector<sbyte> ShiftRightLogicalRoundedNarrowingOdd(Vector<sbyte> even, Vector<short> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingOdd128(even, value, count);
        }

        public static Vector<short> ShiftRightLogicalRoundedNarrowingOdd(Vector<short> even, Vector<int> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingOdd128(even, value, count);
        }

        public static Vector<uint> ShiftRightLogicalRoundedNarrowingOdd(Vector<uint> even, Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalRoundedNarrowingOdd(Vector<ushort> even, Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalRoundedNarrowingSaturateEven(Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingSaturateEven128(value, count);
        }

        public static Vector<uint> ShiftRightLogicalRoundedNarrowingSaturateEven(Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingSaturateEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalRoundedNarrowingSaturateEven(Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingSaturateEven128(value, count);
        }

        public static Vector<byte> ShiftRightLogicalRoundedNarrowingSaturateOdd(Vector<byte> even, Vector<ushort> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<uint> ShiftRightLogicalRoundedNarrowingSaturateOdd(Vector<uint> even, Vector<ulong> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<ushort> ShiftRightLogicalRoundedNarrowingSaturateOdd(Vector<ushort> even, Vector<uint> value, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return ShiftRightLogicalRoundedNarrowingSaturateOdd128(even, value, count);
        }

        public static Vector<byte> VectorTableLookup((Vector<byte> data1, Vector<byte> data2) table, Vector<byte> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<double> VectorTableLookup((Vector<double> data1, Vector<double> data2) table, Vector<ulong> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<float> VectorTableLookup((Vector<float> data1, Vector<float> data2) table, Vector<uint> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<int> VectorTableLookup((Vector<int> data1, Vector<int> data2) table, Vector<uint> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<long> VectorTableLookup((Vector<long> data1, Vector<long> data2) table, Vector<ulong> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<sbyte> VectorTableLookup((Vector<sbyte> data1, Vector<sbyte> data2) table, Vector<byte> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<short> VectorTableLookup((Vector<short> data1, Vector<short> data2) table, Vector<ushort> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<uint> VectorTableLookup((Vector<uint> data1, Vector<uint> data2) table, Vector<uint> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<ulong> VectorTableLookup((Vector<ulong> data1, Vector<ulong> data2) table, Vector<ulong> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<ushort> VectorTableLookup((Vector<ushort> data1, Vector<ushort> data2) table, Vector<ushort> indices) => VectorTableLookup128(table.data1, table.data2, indices);

        public static Vector<byte> XorRotateRight(Vector<byte> left, Vector<byte> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }

        public static Vector<int> XorRotateRight(Vector<int> left, Vector<int> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }

        public static Vector<long> XorRotateRight(Vector<long> left, Vector<long> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }

        public static Vector<sbyte> XorRotateRight(Vector<sbyte> left, Vector<sbyte> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 8) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }

        public static Vector<short> XorRotateRight(Vector<short> left, Vector<short> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }

        public static Vector<uint> XorRotateRight(Vector<uint> left, Vector<uint> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 32) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }

        public static Vector<ulong> XorRotateRight(Vector<ulong> left, Vector<ulong> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 64) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }

        public static Vector<ushort> XorRotateRight(Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte count)
        {
            if (count < 1 || count > 16) throw new ArgumentOutOfRangeException("count");
            return XorRotateRight128(left, right, count);
        }
    }
}

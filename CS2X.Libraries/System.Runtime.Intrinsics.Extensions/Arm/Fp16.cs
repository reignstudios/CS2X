// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;
using System.Runtime.Intrinsics;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class Fp16
    {
        internal Fp16() { }

        public static bool IsSupported => false;

        public static Vector128<ushort> Add(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Subtract(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Multiply(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Divide(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Max(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Min(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> MaxNumber(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> MinNumber(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> AbsoluteDifference(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> MultiplyExtended(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> AddPairwise(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> MaxPairwise(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> MinPairwise(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> MaxNumberPairwise(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> MinNumberPairwise(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Abs(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Negate(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Sqrt(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> RoundToNearest(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> RoundAwayFromZero(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> RoundToNegativeInfinity(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> RoundToPositiveInfinity(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> RoundToZero(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> FusedMultiplyAdd(Vector128<ushort> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> FusedMultiplySubtract(Vector128<ushort> minuend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> CompareEqual(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> CompareGreaterThan(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> CompareGreaterThanOrEqual(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> CompareLessThan(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> CompareLessThanOrEqual(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> AbsoluteCompareGreaterThan(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> AbsoluteCompareGreaterThanOrEqual(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> AbsoluteCompareLessThan(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> AbsoluteCompareLessThanOrEqual(Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<short> ConvertToInt16RoundToZero(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToUInt16RoundToZero(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<short> ConvertToInt16RoundToEven(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToUInt16RoundToEven(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<short> ConvertToInt16RoundAwayFromZero(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToUInt16RoundAwayFromZero(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<short> ConvertToInt16RoundToNegativeInfinity(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToUInt16RoundToNegativeInfinity(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<short> ConvertToInt16RoundToPositiveInfinity(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToUInt16RoundToPositiveInfinity(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToHalf(Vector128<short> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToHalfUnsigned(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Add(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Subtract(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Multiply(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Divide(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Max(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Min(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> MaxNumber(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> MinNumber(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> AbsoluteDifference(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> MultiplyExtended(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> AddPairwise(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> MaxPairwise(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> MinPairwise(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> MaxNumberPairwise(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> MinNumberPairwise(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Abs(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Negate(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> Sqrt(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> RoundToNearest(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> RoundAwayFromZero(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> RoundToNegativeInfinity(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> RoundToPositiveInfinity(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> RoundToZero(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> FusedMultiplyAdd(Vector64<ushort> addend, Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> FusedMultiplySubtract(Vector64<ushort> minuend, Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> CompareEqual(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> CompareGreaterThan(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> CompareGreaterThanOrEqual(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> CompareLessThan(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> CompareLessThanOrEqual(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> AbsoluteCompareGreaterThan(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> AbsoluteCompareGreaterThanOrEqual(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> AbsoluteCompareLessThan(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> AbsoluteCompareLessThanOrEqual(Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<short> ConvertToInt16RoundToZero(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToUInt16RoundToZero(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<short> ConvertToInt16RoundToEven(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToUInt16RoundToEven(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<short> ConvertToInt16RoundAwayFromZero(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToUInt16RoundAwayFromZero(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<short> ConvertToInt16RoundToNegativeInfinity(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToUInt16RoundToNegativeInfinity(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<short> ConvertToInt16RoundToPositiveInfinity(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToUInt16RoundToPositiveInfinity(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToHalf(Vector64<short> value) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToHalfUnsigned(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension fp16" (which needs "--simd-level armv8-a").</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

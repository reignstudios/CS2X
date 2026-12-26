// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class Bf16
    {
        internal Bf16() { }

        public static bool IsSupported => false;

        public static Vector128<float> DotProduct(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> DotProductBySelectedPair(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MatrixMultiplyAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningEvenAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningOddAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningEvenBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningOddBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector64<ushort> ConvertToBFloat16(Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToBFloat16Lower(Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToBFloat16Upper(Vector128<ushort> lower, Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector128<float> ConvertToSingle(Vector64<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<float> ConvertToSingleLower(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<float> ConvertToSingleUpper(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static ushort ConvertToBFloat16(float value) => throw new PlatformNotSupportedException();

        public static float ConvertToSingle(ushort value) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension bf16" (which needs "--simd-level armv8-a").</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class SveBf16
    {
        internal SveBf16() { }

        public static bool IsSupported => false;

        public static Vector<float> DotProduct(Vector<float> addend, Vector<ushort> left, Vector<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector<float> MatrixMultiplyAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector<float> MultiplyWideningEvenAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector<float> MultiplyWideningOddAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector<ushort> ConvertToBFloat16Even(Vector<float> value) => throw new PlatformNotSupportedException();

        public static Vector<ushort> ConvertToBFloat16Odd(Vector<ushort> even, Vector<float> value) => throw new PlatformNotSupportedException();

        public static Vector<float> DotProductBySelectedPair(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector<float> MultiplyWideningEvenBySelectedScalarAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector<float> MultiplyWideningOddBySelectedScalarAndAdd(Vector<float> addend, Vector<ushort> left, Vector<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class SmeF64f64
    {
        internal SmeF64f64() { }

        public static bool IsSupported => false;

        /// <summary>destination = left * right: left has rows * inner numbers, right inner * columns and destination rows * columns, each row by row.</summary>
        public static void MatrixMultiply(double[] left, double[] right, double[] destination, int rows, int inner, int columns) => throw new PlatformNotSupportedException();

        /// <summary>destination = destination + left * right.</summary>
        public static void MatrixMultiplyAdd(double[] left, double[] right, double[] destination, int rows, int inner, int columns) => throw new PlatformNotSupportedException();

        /// <summary>destination[row, column] = destination[row, column] + left[row] * right[column].</summary>
        public static void AddOuterProduct(double[] left, double[] right, double[] destination) => throw new PlatformNotSupportedException();

        /// <summary>destination[row, column] = destination[row, column] - left[row] * right[column].</summary>
        public static void SubtractOuterProduct(double[] left, double[] right, double[] destination) => throw new PlatformNotSupportedException();
        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

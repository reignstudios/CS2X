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
    public abstract class SveI8mm
    {
        internal SveI8mm() { }

        public static bool IsSupported => false;

        public static Vector<int> DotProduct(Vector<int> addend, Vector<byte> left, Vector<sbyte> right) => throw new PlatformNotSupportedException();

        public static Vector<int> DotProduct(Vector<int> addend, Vector<sbyte> left, Vector<byte> right) => throw new PlatformNotSupportedException();

        public static Vector<int> MatrixMultiplyAdd(Vector<int> addend, Vector<sbyte> left, Vector<sbyte> right) => throw new PlatformNotSupportedException();

        public static Vector<uint> MatrixMultiplyAdd(Vector<uint> addend, Vector<byte> left, Vector<byte> right) => throw new PlatformNotSupportedException();

        public static Vector<int> MatrixMultiplyAdd(Vector<int> addend, Vector<byte> left, Vector<sbyte> right) => throw new PlatformNotSupportedException();

        public static Vector<int> DotProductBySelectedQuadruplet(Vector<int> addend, Vector<byte> left, Vector<sbyte> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector<int> DotProductBySelectedQuadruplet(Vector<int> addend, Vector<sbyte> left, Vector<byte> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

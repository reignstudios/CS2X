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
    public abstract class I8mm
    {
        internal I8mm() { }

        public static bool IsSupported => false;

        public static Vector128<int> DotProduct(Vector128<int> addend, Vector128<byte> left, Vector128<sbyte> right) => throw new PlatformNotSupportedException();

        public static Vector64<int> DotProduct(Vector64<int> addend, Vector64<byte> left, Vector64<sbyte> right) => throw new PlatformNotSupportedException();

        public static Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<byte> left, Vector128<sbyte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<byte> left, Vector64<sbyte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<byte> left, Vector128<sbyte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<byte> left, Vector64<sbyte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<sbyte> left, Vector128<byte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector128<int> DotProductBySelectedQuadruplet(Vector128<int> addend, Vector128<sbyte> left, Vector64<byte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<sbyte> left, Vector128<byte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector64<int> DotProductBySelectedQuadruplet(Vector64<int> addend, Vector64<sbyte> left, Vector64<byte> right, [ConstantExpected] byte rightScaledIndex) => throw new PlatformNotSupportedException();

        public static Vector128<int> MatrixMultiplyAdd(Vector128<int> addend, Vector128<sbyte> left, Vector128<sbyte> right) => throw new PlatformNotSupportedException();

        public static Vector128<uint> MatrixMultiplyAdd(Vector128<uint> addend, Vector128<byte> left, Vector128<byte> right) => throw new PlatformNotSupportedException();

        public static Vector128<int> MatrixMultiplyAdd(Vector128<int> addend, Vector128<byte> left, Vector128<sbyte> right) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension i8mm" (which needs "--simd-level armv8-a").</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

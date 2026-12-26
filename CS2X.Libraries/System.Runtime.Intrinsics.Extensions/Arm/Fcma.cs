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
    public abstract class Fcma
    {
        internal Fcma() { }

        public static bool IsSupported => false;

        public static Vector128<float> AddRotate90(Vector128<float> left, Vector128<float> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> AddRotate270(Vector128<float> left, Vector128<float> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAdd(Vector128<float> addend, Vector128<float> left, Vector128<float> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAddRotate90(Vector128<float> addend, Vector128<float> left, Vector128<float> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAddRotate180(Vector128<float> addend, Vector128<float> left, Vector128<float> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAddRotate270(Vector128<float> addend, Vector128<float> left, Vector128<float> right) => throw new PlatformNotSupportedException();

        public static Vector128<double> AddRotate90(Vector128<double> left, Vector128<double> right) => throw new PlatformNotSupportedException();

        public static Vector128<double> AddRotate270(Vector128<double> left, Vector128<double> right) => throw new PlatformNotSupportedException();

        public static Vector128<double> MultiplyAdd(Vector128<double> addend, Vector128<double> left, Vector128<double> right) => throw new PlatformNotSupportedException();

        public static Vector128<double> MultiplyAddRotate90(Vector128<double> addend, Vector128<double> left, Vector128<double> right) => throw new PlatformNotSupportedException();

        public static Vector128<double> MultiplyAddRotate180(Vector128<double> addend, Vector128<double> left, Vector128<double> right) => throw new PlatformNotSupportedException();

        public static Vector128<double> MultiplyAddRotate270(Vector128<double> addend, Vector128<double> left, Vector128<double> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> AddRotate90(Vector64<float> left, Vector64<float> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> AddRotate270(Vector64<float> left, Vector64<float> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyAdd(Vector64<float> addend, Vector64<float> left, Vector64<float> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyAddRotate90(Vector64<float> addend, Vector64<float> left, Vector64<float> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyAddRotate180(Vector64<float> addend, Vector64<float> left, Vector64<float> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyAddRotate270(Vector64<float> addend, Vector64<float> left, Vector64<float> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAddBySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAddRotate90BySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAddRotate180BySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyAddRotate270BySelectedComplex(Vector128<float> addend, Vector128<float> left, Vector128<float> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension fcma" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

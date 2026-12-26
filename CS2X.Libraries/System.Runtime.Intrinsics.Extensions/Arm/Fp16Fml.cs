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
    public abstract class Fp16Fml
    {
        internal Fp16Fml() { }

        public static bool IsSupported => false;

        public static Vector128<float> MultiplyWideningLowerAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningLowerAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningUpperAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningUpperAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyWideningLowerAndAdd(Vector64<float> addend, Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyWideningLowerAndSubtract(Vector64<float> minuend, Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyWideningUpperAndAdd(Vector64<float> addend, Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector64<float> MultiplyWideningUpperAndSubtract(Vector64<float> minuend, Vector64<ushort> left, Vector64<ushort> right) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningLowerBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningLowerBySelectedScalarAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningUpperBySelectedScalarAndAdd(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        public static Vector128<float> MultiplyWideningUpperBySelectedScalarAndSubtract(Vector128<float> minuend, Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte rightIndex) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension fp16fml" (which needs "--simd-level armv8-a").</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;
using System.Runtime.Intrinsics;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class Avx512Bf16
    {
        internal Avx512Bf16() { }

        public static bool IsSupported => false;

        public static Vector256<ushort> ConvertToBFloat16(Vector512<float> value) => throw new PlatformNotSupportedException();

        public static Vector512<ushort> ConvertToBFloat16(Vector512<float> lower, Vector512<float> upper) => throw new PlatformNotSupportedException();

        public static Vector512<float> DotProduct(Vector512<float> addend, Vector512<ushort> left, Vector512<ushort> right) => throw new PlatformNotSupportedException();

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512bf16" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class VL
        {
            internal VL() { }

            public static bool IsSupported => false;

            public static Vector128<ushort> ConvertToBFloat16(Vector128<float> value) => throw new PlatformNotSupportedException();

            public static Vector128<ushort> ConvertToBFloat16(Vector128<float> lower, Vector128<float> upper) => throw new PlatformNotSupportedException();

            public static Vector128<float> DotProduct(Vector128<float> addend, Vector128<ushort> left, Vector128<ushort> right) => throw new PlatformNotSupportedException();

            public static Vector128<ushort> ConvertToBFloat16(Vector256<float> value) => throw new PlatformNotSupportedException();

            public static Vector256<ushort> ConvertToBFloat16(Vector256<float> lower, Vector256<float> upper) => throw new PlatformNotSupportedException();

            public static Vector256<float> DotProduct(Vector256<float> addend, Vector256<ushort> left, Vector256<ushort> right) => throw new PlatformNotSupportedException();
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512bf16" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class X64
        {
            internal X64() { }

            public static bool IsSupported => false;
        }
    }
}

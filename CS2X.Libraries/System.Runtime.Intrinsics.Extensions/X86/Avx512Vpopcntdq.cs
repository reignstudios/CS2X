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
    public abstract class Avx512Vpopcntdq
    {
        internal Avx512Vpopcntdq() { }

        public static bool IsSupported => false;

        public static Vector512<int> PopCount(Vector512<int> value) => throw new PlatformNotSupportedException();

        public static Vector512<uint> PopCount(Vector512<uint> value) => throw new PlatformNotSupportedException();

        public static Vector512<long> PopCount(Vector512<long> value) => throw new PlatformNotSupportedException();

        public static Vector512<ulong> PopCount(Vector512<ulong> value) => throw new PlatformNotSupportedException();

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512vpopcntdq" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class VL
        {
            internal VL() { }

            public static bool IsSupported => false;

            public static Vector128<int> PopCount(Vector128<int> value) => throw new PlatformNotSupportedException();

            public static Vector128<uint> PopCount(Vector128<uint> value) => throw new PlatformNotSupportedException();

            public static Vector128<long> PopCount(Vector128<long> value) => throw new PlatformNotSupportedException();

            public static Vector128<ulong> PopCount(Vector128<ulong> value) => throw new PlatformNotSupportedException();

            public static Vector256<int> PopCount(Vector256<int> value) => throw new PlatformNotSupportedException();

            public static Vector256<uint> PopCount(Vector256<uint> value) => throw new PlatformNotSupportedException();

            public static Vector256<long> PopCount(Vector256<long> value) => throw new PlatformNotSupportedException();

            public static Vector256<ulong> PopCount(Vector256<ulong> value) => throw new PlatformNotSupportedException();
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512vpopcntdq" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class X64
        {
            internal X64() { }

            public static bool IsSupported => false;
        }
    }
}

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
    public abstract class Avx512Vp2intersect
    {
        internal Avx512Vp2intersect() { }

        public static bool IsSupported => false;

        public static (Vector512<int> Left, Vector512<int> Right) Intersect(Vector512<int> left, Vector512<int> right) => throw new PlatformNotSupportedException();

        public static (Vector512<uint> Left, Vector512<uint> Right) Intersect(Vector512<uint> left, Vector512<uint> right) => throw new PlatformNotSupportedException();

        public static (Vector512<long> Left, Vector512<long> Right) Intersect(Vector512<long> left, Vector512<long> right) => throw new PlatformNotSupportedException();

        public static (Vector512<ulong> Left, Vector512<ulong> Right) Intersect(Vector512<ulong> left, Vector512<ulong> right) => throw new PlatformNotSupportedException();

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512vp2intersect" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class VL
        {
            internal VL() { }

            public static bool IsSupported => false;

            public static (Vector128<int> Left, Vector128<int> Right) Intersect(Vector128<int> left, Vector128<int> right) => throw new PlatformNotSupportedException();

            public static (Vector128<uint> Left, Vector128<uint> Right) Intersect(Vector128<uint> left, Vector128<uint> right) => throw new PlatformNotSupportedException();

            public static (Vector128<long> Left, Vector128<long> Right) Intersect(Vector128<long> left, Vector128<long> right) => throw new PlatformNotSupportedException();

            public static (Vector128<ulong> Left, Vector128<ulong> Right) Intersect(Vector128<ulong> left, Vector128<ulong> right) => throw new PlatformNotSupportedException();

            public static (Vector256<int> Left, Vector256<int> Right) Intersect(Vector256<int> left, Vector256<int> right) => throw new PlatformNotSupportedException();

            public static (Vector256<uint> Left, Vector256<uint> Right) Intersect(Vector256<uint> left, Vector256<uint> right) => throw new PlatformNotSupportedException();

            public static (Vector256<long> Left, Vector256<long> Right) Intersect(Vector256<long> left, Vector256<long> right) => throw new PlatformNotSupportedException();

            public static (Vector256<ulong> Left, Vector256<ulong> Right) Intersect(Vector256<ulong> left, Vector256<ulong> right) => throw new PlatformNotSupportedException();
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512vp2intersect" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class X64
        {
            internal X64() { }

            public static bool IsSupported => false;
        }
    }
}

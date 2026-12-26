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
    public abstract class Avx512Bitalg
    {
        internal Avx512Bitalg() { }

        public static bool IsSupported => false;

        public static Vector512<byte> PopCount(Vector512<byte> value) => throw new PlatformNotSupportedException();

        public static Vector512<sbyte> PopCount(Vector512<sbyte> value) => throw new PlatformNotSupportedException();

        public static Vector512<short> PopCount(Vector512<short> value) => throw new PlatformNotSupportedException();

        public static Vector512<ushort> PopCount(Vector512<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector512<byte> ShuffleBits(Vector512<ulong> value, Vector512<byte> indices) => throw new PlatformNotSupportedException();

        /// <summary>The same instructions on vectors of 128 and of 256 bits (AVX-512 VL). IsSupported is true in a build with "--simd-extension avx512bitalg" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class VL
        {
            internal VL() { }

            public static bool IsSupported => false;

            public static Vector128<byte> PopCount(Vector128<byte> value) => throw new PlatformNotSupportedException();

            public static Vector128<sbyte> PopCount(Vector128<sbyte> value) => throw new PlatformNotSupportedException();

            public static Vector128<short> PopCount(Vector128<short> value) => throw new PlatformNotSupportedException();

            public static Vector128<ushort> PopCount(Vector128<ushort> value) => throw new PlatformNotSupportedException();

            public static Vector128<byte> ShuffleBits(Vector128<ulong> value, Vector128<byte> indices) => throw new PlatformNotSupportedException();

            public static Vector256<byte> PopCount(Vector256<byte> value) => throw new PlatformNotSupportedException();

            public static Vector256<sbyte> PopCount(Vector256<sbyte> value) => throw new PlatformNotSupportedException();

            public static Vector256<short> PopCount(Vector256<short> value) => throw new PlatformNotSupportedException();

            public static Vector256<ushort> PopCount(Vector256<ushort> value) => throw new PlatformNotSupportedException();

            public static Vector256<byte> ShuffleBits(Vector256<ulong> value, Vector256<byte> indices) => throw new PlatformNotSupportedException();
        }

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avx512bitalg" (which needs "--simd-level x86-64-v4").</summary>
        public abstract class X64
        {
            internal X64() { }

            public static bool IsSupported => false;
        }
    }
}

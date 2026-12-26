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
    public abstract class AvxNeConvert
    {
        internal AvxNeConvert() { }

        public static bool IsSupported => false;

        public static Vector128<float> BroadcastBFloat16ToVector128Single(ushort value) => throw new PlatformNotSupportedException();

        public static Vector128<float> BroadcastHalfToVector128Single(ushort value) => throw new PlatformNotSupportedException();

        public static Vector128<float> ConvertEvenBFloat16ToVector128Single(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<float> ConvertOddBFloat16ToVector128Single(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<float> ConvertEvenHalfToVector128Single(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<float> ConvertOddHalfToVector128Single(Vector128<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToBFloat16(Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector256<float> BroadcastBFloat16ToVector256Single(ushort value) => throw new PlatformNotSupportedException();

        public static Vector256<float> BroadcastHalfToVector256Single(ushort value) => throw new PlatformNotSupportedException();

        public static Vector256<float> ConvertEvenBFloat16ToVector256Single(Vector256<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector256<float> ConvertOddBFloat16ToVector256Single(Vector256<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector256<float> ConvertEvenHalfToVector256Single(Vector256<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector256<float> ConvertOddHalfToVector256Single(Vector256<ushort> value) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> ConvertToBFloat16(Vector256<float> value) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension avxneconvert" (which needs "--simd-level x86-64-v3").</summary>
        public abstract class X64
        {
            internal X64() { }

            public static bool IsSupported => false;
        }
    }
}

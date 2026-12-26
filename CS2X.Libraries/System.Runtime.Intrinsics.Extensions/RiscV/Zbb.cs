// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;

namespace System.Runtime.Intrinsics.Extensions.RiscV
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class Zbb
    {
        internal Zbb() { }

        public static bool IsSupported => false;

        public static ulong AndNot(ulong value, ulong mask) => throw new PlatformNotSupportedException();

        public static ulong OrNot(ulong value, ulong mask) => throw new PlatformNotSupportedException();

        public static ulong XorNot(ulong left, ulong right) => throw new PlatformNotSupportedException();

        public static int LeadingZeroCount(ulong value) => throw new PlatformNotSupportedException();

        public static int LeadingZeroCount(uint value) => throw new PlatformNotSupportedException();

        public static int TrailingZeroCount(ulong value) => throw new PlatformNotSupportedException();

        public static int TrailingZeroCount(uint value) => throw new PlatformNotSupportedException();

        public static int PopCount(ulong value) => throw new PlatformNotSupportedException();

        public static int PopCount(uint value) => throw new PlatformNotSupportedException();

        public static long Max(long left, long right) => throw new PlatformNotSupportedException();

        public static ulong Max(ulong left, ulong right) => throw new PlatformNotSupportedException();

        public static long Min(long left, long right) => throw new PlatformNotSupportedException();

        public static ulong Min(ulong left, ulong right) => throw new PlatformNotSupportedException();

        public static long SignExtendByte(ulong value) => throw new PlatformNotSupportedException();

        public static long SignExtendHalfword(ulong value) => throw new PlatformNotSupportedException();

        public static ulong ZeroExtendHalfword(ulong value) => throw new PlatformNotSupportedException();

        public static ulong RotateLeft(ulong value, int count) => throw new PlatformNotSupportedException();

        public static uint RotateLeft(uint value, int count) => throw new PlatformNotSupportedException();

        public static ulong RotateRight(ulong value, int count) => throw new PlatformNotSupportedException();

        public static uint RotateRight(uint value, int count) => throw new PlatformNotSupportedException();

        public static ulong OrCombineBytes(ulong value) => throw new PlatformNotSupportedException();

        public static ulong ReverseBytes(ulong value) => throw new PlatformNotSupportedException();
    }
}

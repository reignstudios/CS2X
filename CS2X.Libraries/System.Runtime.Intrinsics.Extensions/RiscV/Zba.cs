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
    public abstract class Zba
    {
        internal Zba() { }

        public static bool IsSupported => false;

        public static ulong ShiftLeft1Add(ulong value, ulong addend) => throw new PlatformNotSupportedException();

        public static ulong ShiftLeft2Add(ulong value, ulong addend) => throw new PlatformNotSupportedException();

        public static ulong ShiftLeft3Add(ulong value, ulong addend) => throw new PlatformNotSupportedException();

        public static ulong AddUnsignedWord(uint value, ulong addend) => throw new PlatformNotSupportedException();

        public static ulong ShiftLeft1AddUnsignedWord(uint value, ulong addend) => throw new PlatformNotSupportedException();

        public static ulong ShiftLeft2AddUnsignedWord(uint value, ulong addend) => throw new PlatformNotSupportedException();

        public static ulong ShiftLeft3AddUnsignedWord(uint value, ulong addend) => throw new PlatformNotSupportedException();

        public static ulong ShiftLeftUnsignedWord(uint value, int count) => throw new PlatformNotSupportedException();
    }
}

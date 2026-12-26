// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;
using System.Numerics;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class SveBitperm
    {
        internal SveBitperm() { }

        public static bool IsSupported => false;

        public static Vector<byte> BitDeposit(Vector<byte> value, Vector<byte> mask) => throw new PlatformNotSupportedException();

        public static Vector<ushort> BitDeposit(Vector<ushort> value, Vector<ushort> mask) => throw new PlatformNotSupportedException();

        public static Vector<uint> BitDeposit(Vector<uint> value, Vector<uint> mask) => throw new PlatformNotSupportedException();

        public static Vector<ulong> BitDeposit(Vector<ulong> value, Vector<ulong> mask) => throw new PlatformNotSupportedException();

        public static Vector<byte> BitExtract(Vector<byte> value, Vector<byte> mask) => throw new PlatformNotSupportedException();

        public static Vector<ushort> BitExtract(Vector<ushort> value, Vector<ushort> mask) => throw new PlatformNotSupportedException();

        public static Vector<uint> BitExtract(Vector<uint> value, Vector<uint> mask) => throw new PlatformNotSupportedException();

        public static Vector<ulong> BitExtract(Vector<ulong> value, Vector<ulong> mask) => throw new PlatformNotSupportedException();

        public static Vector<byte> BitGroup(Vector<byte> value, Vector<byte> mask) => throw new PlatformNotSupportedException();

        public static Vector<ushort> BitGroup(Vector<ushort> value, Vector<ushort> mask) => throw new PlatformNotSupportedException();

        public static Vector<uint> BitGroup(Vector<uint> value, Vector<uint> mask) => throw new PlatformNotSupportedException();

        public static Vector<ulong> BitGroup(Vector<ulong> value, Vector<ulong> mask) => throw new PlatformNotSupportedException();

        /// <summary>The class for 64-bit programs: this extension is for ARM64 only, so it says what the outer class says.</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

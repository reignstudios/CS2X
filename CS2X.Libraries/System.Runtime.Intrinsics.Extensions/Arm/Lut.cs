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
    public abstract class Lut
    {
        internal Lut() { }

        public static bool IsSupported => false;

        public static Vector128<byte> Lookup2Bit(Vector128<byte> table, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<sbyte> Lookup2Bit(Vector128<sbyte> table, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Lookup2Bit(Vector128<ushort> table, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<short> Lookup2Bit(Vector128<short> table, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<byte> Lookup4Bit(Vector128<byte> table, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<sbyte> Lookup4Bit(Vector128<sbyte> table, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<ushort> Lookup4Bit(Vector128<ushort> table0, Vector128<ushort> table1, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<short> Lookup4Bit(Vector128<short> table0, Vector128<short> table1, Vector128<byte> indices, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension lut" (which needs "--simd-level armv8-a").</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics;

namespace System.Runtime.Intrinsics.Extensions.X86
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class Sha
    {
        internal Sha() { }

        public static bool IsSupported => false;

        public static Vector128<uint> Sha1MessageSchedule1(Vector128<uint> left, Vector128<uint> right) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Sha1MessageSchedule2(Vector128<uint> left, Vector128<uint> right) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Sha1NextE(Vector128<uint> state, Vector128<uint> message) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Sha1FourRounds(Vector128<uint> state, Vector128<uint> message, [ConstantExpected] byte function) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Sha256MessageSchedule1(Vector128<uint> left, Vector128<uint> right) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Sha256MessageSchedule2(Vector128<uint> left, Vector128<uint> right) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Sha256TwoRounds(Vector128<uint> state, Vector128<uint> other, Vector128<uint> messageAndConstants) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha" (which needs "--simd-level x86-64-v1").</summary>
        public abstract class X64
        {
            internal X64() { }

            public static bool IsSupported => false;
        }
    }
}

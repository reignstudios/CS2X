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
    public abstract class Sm3
    {
        internal Sm3() { }

        public static bool IsSupported => false;

        public static Vector128<uint> MessageSchedule1(Vector128<uint> first, Vector128<uint> second, Vector128<uint> third) => throw new PlatformNotSupportedException();

        public static Vector128<uint> MessageSchedule2(Vector128<uint> first, Vector128<uint> second, Vector128<uint> third) => throw new PlatformNotSupportedException();

        public static Vector128<uint> TwoRounds(Vector128<uint> state, Vector128<uint> other, Vector128<uint> message, [ConstantExpected] byte round) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sm3" (which needs "--simd-level x86-64-v3").</summary>
        public abstract class X64
        {
            internal X64() { }

            public static bool IsSupported => false;
        }
    }
}

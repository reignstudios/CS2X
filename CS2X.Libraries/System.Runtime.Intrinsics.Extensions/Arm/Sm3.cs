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
    public abstract class Sm3
    {
        internal Sm3() { }

        public static bool IsSupported => false;

        public static Vector128<uint> Ss1(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Tt1A(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Tt1B(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Tt2A(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<uint> Tt2B(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c, [ConstantExpected] byte index) => throw new PlatformNotSupportedException();

        public static Vector128<uint> ScheduleUpdate0(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c) => throw new PlatformNotSupportedException();

        public static Vector128<uint> ScheduleUpdate1(Vector128<uint> a, Vector128<uint> b, Vector128<uint> c) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sm4" (which needs "--simd-level armv8-a").</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

// Written by a generator (it is not in the repository) from the class of the same name of the core library
// (CS2X.CoreLib.C/System/Runtime/Intrinsics/Extensions): it is written again, or changed by hand, when that
// class changes. Tests/CS2X.Tests holds the two to each other (AGENTS.md, "Vectors and SIMD").

using System;
using System.Runtime.Intrinsics;

namespace System.Runtime.Intrinsics.Extensions.Arm
{
    /// <summary>
    /// The class of this name of CS2X, for a program that runs on .NET: IsSupported is false, here and in the
    /// classes inside, and every method throws PlatformNotSupportedException, as the methods of the intrinsics
    /// classes of .NET do on a processor without the instructions. A program compiled with CS2X gets the
    /// class of its core library, where the instructions are.
    /// </summary>
    public abstract class Sha512
    {
        internal Sha512() { }

        public static bool IsSupported => false;

        public static Vector128<ulong> HashUpdate1(Vector128<ulong> hash_ed, Vector128<ulong> hash_gf, Vector128<ulong> kwh_kwh2) => throw new PlatformNotSupportedException();

        public static Vector128<ulong> HashUpdate2(Vector128<ulong> sum_ab, Vector128<ulong> hash_c_, Vector128<ulong> hash_ab) => throw new PlatformNotSupportedException();

        public static Vector128<ulong> ScheduleUpdate0(Vector128<ulong> w0_1, Vector128<ulong> w2_) => throw new PlatformNotSupportedException();

        public static Vector128<ulong> ScheduleUpdate1(Vector128<ulong> s01_s02, Vector128<ulong> w14_15, Vector128<ulong> w9_10) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension sha3" (which needs "--simd-level armv8-a").</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

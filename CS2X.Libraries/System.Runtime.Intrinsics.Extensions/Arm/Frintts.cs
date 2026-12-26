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
    public abstract class Frintts
    {
        internal Frintts() { }

        public static bool IsSupported => false;

        public static Vector128<float> RoundToInt32(Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector128<double> RoundToInt32(Vector128<double> value) => throw new PlatformNotSupportedException();

        public static Vector64<float> RoundToInt32(Vector64<float> value) => throw new PlatformNotSupportedException();

        public static float RoundToInt32(float value) => throw new PlatformNotSupportedException();

        public static double RoundToInt32(double value) => throw new PlatformNotSupportedException();

        public static Vector128<float> RoundToInt32TowardZero(Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector128<double> RoundToInt32TowardZero(Vector128<double> value) => throw new PlatformNotSupportedException();

        public static Vector64<float> RoundToInt32TowardZero(Vector64<float> value) => throw new PlatformNotSupportedException();

        public static float RoundToInt32TowardZero(float value) => throw new PlatformNotSupportedException();

        public static double RoundToInt32TowardZero(double value) => throw new PlatformNotSupportedException();

        public static Vector128<float> RoundToInt64(Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector128<double> RoundToInt64(Vector128<double> value) => throw new PlatformNotSupportedException();

        public static Vector64<float> RoundToInt64(Vector64<float> value) => throw new PlatformNotSupportedException();

        public static float RoundToInt64(float value) => throw new PlatformNotSupportedException();

        public static double RoundToInt64(double value) => throw new PlatformNotSupportedException();

        public static Vector128<float> RoundToInt64TowardZero(Vector128<float> value) => throw new PlatformNotSupportedException();

        public static Vector128<double> RoundToInt64TowardZero(Vector128<double> value) => throw new PlatformNotSupportedException();

        public static Vector64<float> RoundToInt64TowardZero(Vector64<float> value) => throw new PlatformNotSupportedException();

        public static float RoundToInt64TowardZero(float value) => throw new PlatformNotSupportedException();

        public static double RoundToInt64TowardZero(double value) => throw new PlatformNotSupportedException();

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-extension frintts" (which needs "--simd-level armv8-a"), and with "--simd-level armv9-a".</summary>
        public abstract class Arm64
        {
            internal Arm64() { }

            public static bool IsSupported => false;
        }
    }
}

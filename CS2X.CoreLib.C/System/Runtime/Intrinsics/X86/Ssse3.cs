// Written by a generator (it is not in the repository): the methods are those of .NET, and each is the
// function of the C compiler it names in Native/cs2x_intrinsics_x86.h. A change is made in the generator's
// output by hand, here and in the header, or by writing such a generator again (AGENTS.md, "Vectors and
// SIMD"). The methods of .NET that take a pointer are not here: CS2X has no pointers.

using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.Intrinsics.X86
{
    /// <summary>SSSE3. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
    [CS2X.NativeFeature("intrinsics-x86-ssse3")]
    public abstract class Ssse3 : Sse3
    {
        internal Ssse3() { }

        public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Ssse3_IsSupported")] get; }

        [CS2X.Native("cs2x_x86_Ssse3_Abs_v128i8")]
        public static extern Vector128<byte> Abs(Vector128<sbyte> value);

        [CS2X.Native("cs2x_x86_Ssse3_Abs_v128i16")]
        public static extern Vector128<ushort> Abs(Vector128<short> value);

        [CS2X.Native("cs2x_x86_Ssse3_Abs_v128i32")]
        public static extern Vector128<uint> Abs(Vector128<int> value);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128i8_v128i8_u8")]
        public static extern Vector128<sbyte> AlignRight(Vector128<sbyte> left, Vector128<sbyte> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128u8_v128u8_u8")]
        public static extern Vector128<byte> AlignRight(Vector128<byte> left, Vector128<byte> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128i16_v128i16_u8")]
        public static extern Vector128<short> AlignRight(Vector128<short> left, Vector128<short> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128u16_v128u16_u8")]
        public static extern Vector128<ushort> AlignRight(Vector128<ushort> left, Vector128<ushort> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128i32_v128i32_u8")]
        public static extern Vector128<int> AlignRight(Vector128<int> left, Vector128<int> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128u32_v128u32_u8")]
        public static extern Vector128<uint> AlignRight(Vector128<uint> left, Vector128<uint> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128i64_v128i64_u8")]
        public static extern Vector128<long> AlignRight(Vector128<long> left, Vector128<long> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_AlignRight_v128u64_v128u64_u8")]
        public static extern Vector128<ulong> AlignRight(Vector128<ulong> left, Vector128<ulong> right, [ConstantExpected] byte mask);

        [CS2X.Native("cs2x_x86_Ssse3_HorizontalAdd_v128i16_v128i16")]
        public static extern Vector128<short> HorizontalAdd(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Ssse3_HorizontalAdd_v128i32_v128i32")]
        public static extern Vector128<int> HorizontalAdd(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Ssse3_HorizontalAddSaturate_v128i16_v128i16")]
        public static extern Vector128<short> HorizontalAddSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Ssse3_HorizontalSubtract_v128i16_v128i16")]
        public static extern Vector128<short> HorizontalSubtract(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Ssse3_HorizontalSubtract_v128i32_v128i32")]
        public static extern Vector128<int> HorizontalSubtract(Vector128<int> left, Vector128<int> right);

        [CS2X.Native("cs2x_x86_Ssse3_HorizontalSubtractSaturate_v128i16_v128i16")]
        public static extern Vector128<short> HorizontalSubtractSaturate(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Ssse3_MultiplyAddAdjacent_v128u8_v128i8")]
        public static extern Vector128<short> MultiplyAddAdjacent(Vector128<byte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Ssse3_MultiplyHighRoundScale_v128i16_v128i16")]
        public static extern Vector128<short> MultiplyHighRoundScale(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Ssse3_Shuffle_v128i8_v128i8")]
        public static extern Vector128<sbyte> Shuffle(Vector128<sbyte> value, Vector128<sbyte> mask);

        [CS2X.Native("cs2x_x86_Ssse3_Shuffle_v128u8_v128u8")]
        public static extern Vector128<byte> Shuffle(Vector128<byte> value, Vector128<byte> mask);

        [CS2X.Native("cs2x_x86_Ssse3_Sign_v128i8_v128i8")]
        public static extern Vector128<sbyte> Sign(Vector128<sbyte> left, Vector128<sbyte> right);

        [CS2X.Native("cs2x_x86_Ssse3_Sign_v128i16_v128i16")]
        public static extern Vector128<short> Sign(Vector128<short> left, Vector128<short> right);

        [CS2X.Native("cs2x_x86_Ssse3_Sign_v128i32_v128i32")]
        public static extern Vector128<int> Sign(Vector128<int> left, Vector128<int> right);

        /// <summary>The instructions of the class that only a 64-bit program has. IsSupported is true in a build with "--simd-level x86-64-v2" and up.</summary>
        [CS2X.NativeFeature("intrinsics-x86-ssse3")]
        public new abstract class X64 : Sse3.X64
        {
            internal X64() { }

            public static new extern bool IsSupported { [CS2X.Native("cs2x_x86_Ssse3_X64_IsSupported")] get; }
        }
    }
}

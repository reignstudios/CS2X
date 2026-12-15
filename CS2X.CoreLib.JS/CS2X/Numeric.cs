namespace CS2X
{
    /// <summary>
    /// The operators of a type parameter that is a number type, for generic code of the core
    /// library that computes with values of a type parameter: the vector types. C# has no
    /// operator for such a value. A generic type or method unfolds into one copy per
    /// combination of type arguments, and in each copy the compiler writes a call of this class
    /// as the operator of the type, as a program writes it for that type:
    ///
    ///     CS2X.Numeric&lt;T&gt;.Add(a, b)      "(uint)(a + b)" in the copy for uint, "(byte)(a + b)" in the one for byte, "a + b" in the one for float
    ///
    /// Nothing is called when the program runs. The result of an integer type is cast to the
    /// type, which is how a program says that it relies on a number that wraps around ("Numbers
    /// on each target" in DOCS.md): a program can write that cast for a single number and has no
    /// place to write it for the elements of a vector. A float and a double are the numbers of
    /// the target. T is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a
    /// call for another type is an error where the program is built.
    ///
    /// The members have no code: the compiler knows them by name (CS2X.IntermediateSyntax).
    /// </summary>
    internal static class Numeric<T>
    {
        /// <summary>The size of the type in bytes.</summary>
        public static extern int Size { get; }

        /// <summary>The value with every bit set: -1, the largest value of an unsigned type, NaN for float and double.</summary>
        public static extern T AllBitsSet { get; }

        public static extern T Add(T left, T right);
        public static extern T Subtract(T left, T right);
        public static extern T Multiply(T left, T right);
        public static extern T Divide(T left, T right);

        /// <summary>"-value"; "0 - value" for an unsigned type.</summary>
        public static extern T Negate(T value);

        // The operators on the bits are those of the integer types: float and double have none, and a call for them is an error.
        public static extern T And(T left, T right);
        public static extern T Or(T left, T right);
        public static extern T Xor(T left, T right);
        public static extern T Not(T value);

        public static extern bool Equal(T left, T right);
        public static extern bool Less(T left, T right);
        public static extern bool LessOrEqual(T left, T right);

        /// <summary>"(double)value"</summary>
        public static extern double ToDouble(T value);

        /// <summary>"(T)value"</summary>
        public static extern T FromDouble(double value);

        /// <summary>"(T)value"</summary>
        public static extern T FromInt32(int value);
    }
}

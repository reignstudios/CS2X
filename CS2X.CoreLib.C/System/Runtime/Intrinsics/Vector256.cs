using System.Collections.Generic;

#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Runtime.Intrinsics
{
    // Vector256<T>: 256 bits of elements of one primitive number type that are computed with
    // together. T is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a
    // Vector256<T> of anything else is a build error.
    //
    // The type and all its operations are native code (Native/cs2x_vectors.h), which a program
    // gets only when it uses the type. "{T}" in a native name stands for the element type, so
    // Vector256<float> is the C type cs2x_vector256_single and its + is the C function
    // cs2x_vector256_single_add. What the vector is in C is decided there, by the platform, the
    // C compiler and the options of the build ("cs2x --simd-level", "cs2x --simd-vector256",
    // "cs2x --no-simd"): one SIMD register, two of half the width, or a struct of the elements.
    // The C# here and the C generated from it are the same in every case, and so is every result.
    //
    // A vector is a value type and no object, so it has no Equals(object).

    [CS2X.Native("cs2x_vector256_{T}")]
    [CS2X.NativeFeature("vectors-256")]
    public struct Vector256<T> where T : struct
    {
        /// <summary>The number of elements of a vector.</summary>
        public static extern int Count { [CS2X.Native("cs2x_vector256_{T}_count")] get; }

        public static extern Vector256<T> Zero { [CS2X.Native("cs2x_vector256_{T}_zero")] get; }

        public static extern Vector256<T> One { [CS2X.Native("cs2x_vector256_{T}_one")] get; }

        public static extern Vector256<T> AllBitsSet { [CS2X.Native("cs2x_vector256_{T}_all_bits_set")] get; }

        public extern T this[int index] { [CS2X.Native("cs2x_vector256_{T}_get_element")] get; }

        // What Vector256.CopyTo calls: the native function takes the vector by its address.
        [CS2X.Native("cs2x_vector256_{T}_copy_to")]
        internal extern void Store(T[] destination, int index);

        [CS2X.Native("cs2x_vector256_{T}_add")]
        public static extern Vector256<T> operator +(Vector256<T> left, Vector256<T> right);

        [CS2X.Native("cs2x_vector256_{T}_subtract")]
        public static extern Vector256<T> operator -(Vector256<T> left, Vector256<T> right);

        [CS2X.Native("cs2x_vector256_{T}_multiply")]
        public static extern Vector256<T> operator *(Vector256<T> left, Vector256<T> right);

        public static Vector256<T> operator *(Vector256<T> left, T right)
        {
            return left * Vector256.Create(right);
        }

        public static Vector256<T> operator *(T left, Vector256<T> right)
        {
            return Vector256.Create(left) * right;
        }

        [CS2X.Native("cs2x_vector256_{T}_divide")]
        public static extern Vector256<T> operator /(Vector256<T> left, Vector256<T> right);

        public static Vector256<T> operator /(Vector256<T> left, T right)
        {
            return left / Vector256.Create(right);
        }

        [CS2X.Native("cs2x_vector256_{T}_negate")]
        public static extern Vector256<T> operator -(Vector256<T> value);

        [CS2X.Native("cs2x_vector256_{T}_bitwise_and")]
        public static extern Vector256<T> operator &(Vector256<T> left, Vector256<T> right);

        [CS2X.Native("cs2x_vector256_{T}_bitwise_or")]
        public static extern Vector256<T> operator |(Vector256<T> left, Vector256<T> right);

        [CS2X.Native("cs2x_vector256_{T}_xor")]
        public static extern Vector256<T> operator ^(Vector256<T> left, Vector256<T> right);

        [CS2X.Native("cs2x_vector256_{T}_ones_complement")]
        public static extern Vector256<T> operator ~(Vector256<T> value);

        /// <summary>True when every element equals the element of the other vector.</summary>
        [CS2X.Native("cs2x_vector256_{T}_equals_all")]
        public static extern bool operator ==(Vector256<T> left, Vector256<T> right);

        public static bool operator !=(Vector256<T> left, Vector256<T> right)
        {
            return !(left == right);
        }

        public bool Equals(Vector256<T> other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            uint hash = 0;
            for (int i = 0; i < Count; i++) hash = hash * 31 + (uint)EqualityComparer<T>.Default.GetHashCode(this[i]);
            return (int)hash;
        }

        public override string ToString()
        {
            string text = "<" + this[0];
            for (int i = 1; i < Count; i++) text = text + ", " + this[i];
            return text + ">";
        }
    }

    // How a Vector256<T> is made, and its operations that are not operators. The comparisons
    // give a vector with all bits of an element set where the comparison holds and no bit set
    // where it does not, which is what ConditionalSelect takes; "All" and "Any" give a bool for
    // the whole vector.
    [CS2X.NativeFeature("vectors-256")]
    public static class Vector256
    {
        /// <summary>True when a Vector256 is one SIMD register in this build.</summary>
        public static extern bool IsHardwareAccelerated { [CS2X.Native("cs2x_vector256_is_hardware_accelerated")] get; }

        /// <summary>A vector with every element set to the value.</summary>
        [CS2X.Native("cs2x_vector256_{T}_create")]
        public static extern Vector256<T> Create<T>(T value) where T : struct;

        /// <summary>A vector of the elements values[index] and up. The array must have Count elements from there.</summary>
        [CS2X.Native("cs2x_vector256_{T}_from_array")]
        public static extern Vector256<T> Create<T>(T[] values, int index) where T : struct;

        /// <summary>A vector of the first Count elements of the array.</summary>
        public static Vector256<T> Create<T>(T[] values) where T : struct { return Create(values, 0); }

        /// <summary>A vector of the elements of two vectors of half the width, one after the other.</summary>
        [CS2X.Native("cs2x_vector256_{T}_from_halves")]
        public static extern Vector256<T> Create<T>(Vector128<T> lower, Vector128<T> upper) where T : struct;

        /// <summary>The first half of the elements.</summary>
        [CS2X.Native("cs2x_vector256_{T}_get_lower")]
        public static extern Vector128<T> GetLower<T>(this Vector256<T> vector) where T : struct;

        /// <summary>The second half of the elements.</summary>
        [CS2X.Native("cs2x_vector256_{T}_get_upper")]
        public static extern Vector128<T> GetUpper<T>(this Vector256<T> vector) where T : struct;

        public static T GetElement<T>(this Vector256<T> vector, int index) where T : struct { return vector[index]; }

        /// <summary>The vector with one element replaced.</summary>
        [CS2X.Native("cs2x_vector256_{T}_with_element")]
        public static extern Vector256<T> WithElement<T>(this Vector256<T> vector, int index, T value) where T : struct;

        /// <summary>The first element.</summary>
        public static T ToScalar<T>(this Vector256<T> vector) where T : struct { return vector[0]; }

        /// <summary>Stores the elements in destination[index] and up. The array must have Count elements from there.</summary>
        public static void CopyTo<T>(this Vector256<T> vector, T[] destination, int index) where T : struct { vector.Store(destination, index); }

        public static void CopyTo<T>(this Vector256<T> vector, T[] destination) where T : struct { vector.Store(destination, 0); }

        public static Vector256<T> Add<T>(Vector256<T> left, Vector256<T> right) where T : struct { return left + right; }
        public static Vector256<T> Subtract<T>(Vector256<T> left, Vector256<T> right) where T : struct { return left - right; }
        public static Vector256<T> Multiply<T>(Vector256<T> left, Vector256<T> right) where T : struct { return left * right; }
        public static Vector256<T> Multiply<T>(Vector256<T> left, T right) where T : struct { return left * right; }
        public static Vector256<T> Multiply<T>(T left, Vector256<T> right) where T : struct { return left * right; }
        public static Vector256<T> Divide<T>(Vector256<T> left, Vector256<T> right) where T : struct { return left / right; }
        public static Vector256<T> Divide<T>(Vector256<T> left, T right) where T : struct { return left / right; }
        public static Vector256<T> Negate<T>(Vector256<T> value) where T : struct { return -value; }
        public static Vector256<T> BitwiseAnd<T>(Vector256<T> left, Vector256<T> right) where T : struct { return left & right; }
        public static Vector256<T> BitwiseOr<T>(Vector256<T> left, Vector256<T> right) where T : struct { return left | right; }
        public static Vector256<T> Xor<T>(Vector256<T> left, Vector256<T> right) where T : struct { return left ^ right; }
        public static Vector256<T> OnesComplement<T>(Vector256<T> value) where T : struct { return ~value; }

        /// <summary>left &amp; ~right</summary>
        [CS2X.Native("cs2x_vector256_{T}_and_not")]
        public static extern Vector256<T> AndNot<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        /// <summary>The bits of left where the bits of condition are set and the bits of right where they are not.</summary>
        [CS2X.Native("cs2x_vector256_{T}_conditional_select")]
        public static extern Vector256<T> ConditionalSelect<T>(Vector256<T> condition, Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_equals")]
        public static extern Vector256<T> Equals<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_equals_all")]
        public static extern bool EqualsAll<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_equals_any")]
        public static extern bool EqualsAny<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_less_than")]
        public static extern Vector256<T> LessThan<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_less_than_all")]
        public static extern bool LessThanAll<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_less_than_any")]
        public static extern bool LessThanAny<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_less_than_or_equal")]
        public static extern Vector256<T> LessThanOrEqual<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_less_than_or_equal_all")]
        public static extern bool LessThanOrEqualAll<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_less_than_or_equal_any")]
        public static extern bool LessThanOrEqualAny<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_greater_than")]
        public static extern Vector256<T> GreaterThan<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_greater_than_all")]
        public static extern bool GreaterThanAll<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_greater_than_any")]
        public static extern bool GreaterThanAny<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_greater_than_or_equal")]
        public static extern Vector256<T> GreaterThanOrEqual<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_greater_than_or_equal_all")]
        public static extern bool GreaterThanOrEqualAll<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_greater_than_or_equal_any")]
        public static extern bool GreaterThanOrEqualAny<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector256_{T}_min")]
        public static extern Vector256<T> Min<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector256_{T}_max")]
        public static extern Vector256<T> Max<T>(Vector256<T> left, Vector256<T> right) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_abs")]
        public static extern Vector256<T> Abs<T>(Vector256<T> value) where T : struct;

        [CS2X.Native("cs2x_vector256_{T}_square_root")]
        public static extern Vector256<T> Sqrt<T>(Vector256<T> value) where T : struct;

        /// <summary>The elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector256_{T}_sum")]
        public static extern T Sum<T>(Vector256<T> value) where T : struct;

        /// <summary>The products of the elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector256_{T}_dot")]
        public static extern T Dot<T>(Vector256<T> left, Vector256<T> right) where T : struct;
    }
}

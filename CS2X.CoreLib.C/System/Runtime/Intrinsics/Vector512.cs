using System.Collections.Generic;

#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Runtime.Intrinsics
{
    // Vector512<T>: 512 bits of elements of one primitive number type that are computed with
    // together. T is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a
    // Vector512<T> of anything else is a build error.
    //
    // The type and all its operations are native code (Native/cs2x_vectors.h), which a program
    // gets only when it uses the type. "{T}" in a native name stands for the element type, so
    // Vector512<float> is the C type cs2x_vector512_single and its + is the C function
    // cs2x_vector512_single_add. What the vector is in C is decided there, by the platform, the
    // C compiler and the options of the build ("cs2x --simd-level", "cs2x --simd-vector512",
    // "cs2x --no-simd"): one SIMD register, two of half the width, or a struct of the elements.
    // The C# here and the C generated from it are the same in every case, and so is every result.
    //
    // A vector is a value type and no object, so it has no Equals(object).

    [CS2X.Native("cs2x_vector512_{T}")]
    [CS2X.NativeFeature("vectors-512")]
    public struct Vector512<T> where T : struct
    {
        /// <summary>The number of elements of a vector.</summary>
        public static extern int Count { [CS2X.Native("cs2x_vector512_{T}_count")] get; }

        public static extern Vector512<T> Zero { [CS2X.Native("cs2x_vector512_{T}_zero")] get; }

        public static extern Vector512<T> One { [CS2X.Native("cs2x_vector512_{T}_one")] get; }

        public static extern Vector512<T> AllBitsSet { [CS2X.Native("cs2x_vector512_{T}_all_bits_set")] get; }

        public extern T this[int index] { [CS2X.Native("cs2x_vector512_{T}_get_element")] get; }

        // What Vector512.CopyTo calls: the native function takes the vector by its address.
        [CS2X.Native("cs2x_vector512_{T}_copy_to")]
        internal extern void Store(T[] destination, int index);

        [CS2X.Native("cs2x_vector512_{T}_add")]
        public static extern Vector512<T> operator +(Vector512<T> left, Vector512<T> right);

        [CS2X.Native("cs2x_vector512_{T}_subtract")]
        public static extern Vector512<T> operator -(Vector512<T> left, Vector512<T> right);

        [CS2X.Native("cs2x_vector512_{T}_multiply")]
        public static extern Vector512<T> operator *(Vector512<T> left, Vector512<T> right);

        public static Vector512<T> operator *(Vector512<T> left, T right)
        {
            return left * Vector512.Create(right);
        }

        public static Vector512<T> operator *(T left, Vector512<T> right)
        {
            return Vector512.Create(left) * right;
        }

        [CS2X.Native("cs2x_vector512_{T}_divide")]
        public static extern Vector512<T> operator /(Vector512<T> left, Vector512<T> right);

        public static Vector512<T> operator /(Vector512<T> left, T right)
        {
            return left / Vector512.Create(right);
        }

        [CS2X.Native("cs2x_vector512_{T}_negate")]
        public static extern Vector512<T> operator -(Vector512<T> value);

        [CS2X.Native("cs2x_vector512_{T}_bitwise_and")]
        public static extern Vector512<T> operator &(Vector512<T> left, Vector512<T> right);

        [CS2X.Native("cs2x_vector512_{T}_bitwise_or")]
        public static extern Vector512<T> operator |(Vector512<T> left, Vector512<T> right);

        [CS2X.Native("cs2x_vector512_{T}_xor")]
        public static extern Vector512<T> operator ^(Vector512<T> left, Vector512<T> right);

        [CS2X.Native("cs2x_vector512_{T}_ones_complement")]
        public static extern Vector512<T> operator ~(Vector512<T> value);

        /// <summary>True when every element equals the element of the other vector.</summary>
        [CS2X.Native("cs2x_vector512_{T}_equals_all")]
        public static extern bool operator ==(Vector512<T> left, Vector512<T> right);

        public static bool operator !=(Vector512<T> left, Vector512<T> right)
        {
            return !(left == right);
        }

        public bool Equals(Vector512<T> other)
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

    // How a Vector512<T> is made, and its operations that are not operators. The comparisons
    // give a vector with all bits of an element set where the comparison holds and no bit set
    // where it does not, which is what ConditionalSelect takes; "All" and "Any" give a bool for
    // the whole vector.
    [CS2X.NativeFeature("vectors-512")]
    public static class Vector512
    {
        /// <summary>True when a Vector512 is one SIMD register in this build.</summary>
        public static extern bool IsHardwareAccelerated { [CS2X.Native("cs2x_vector512_is_hardware_accelerated")] get; }

        /// <summary>A vector with every element set to the value.</summary>
        [CS2X.Native("cs2x_vector512_{T}_create")]
        public static extern Vector512<T> Create<T>(T value) where T : struct;

        /// <summary>A vector of the elements values[index] and up. The array must have Count elements from there.</summary>
        [CS2X.Native("cs2x_vector512_{T}_from_array")]
        public static extern Vector512<T> Create<T>(T[] values, int index) where T : struct;

        /// <summary>A vector of the first Count elements of the array.</summary>
        public static Vector512<T> Create<T>(T[] values) where T : struct { return Create(values, 0); }

        /// <summary>A vector of the elements of two vectors of half the width, one after the other.</summary>
        [CS2X.Native("cs2x_vector512_{T}_from_halves")]
        public static extern Vector512<T> Create<T>(Vector256<T> lower, Vector256<T> upper) where T : struct;

        /// <summary>The first half of the elements.</summary>
        [CS2X.Native("cs2x_vector512_{T}_get_lower")]
        public static extern Vector256<T> GetLower<T>(this Vector512<T> vector) where T : struct;

        /// <summary>The second half of the elements.</summary>
        [CS2X.Native("cs2x_vector512_{T}_get_upper")]
        public static extern Vector256<T> GetUpper<T>(this Vector512<T> vector) where T : struct;

        public static T GetElement<T>(this Vector512<T> vector, int index) where T : struct { return vector[index]; }

        /// <summary>The vector with one element replaced.</summary>
        [CS2X.Native("cs2x_vector512_{T}_with_element")]
        public static extern Vector512<T> WithElement<T>(this Vector512<T> vector, int index, T value) where T : struct;

        /// <summary>The first element.</summary>
        public static T ToScalar<T>(this Vector512<T> vector) where T : struct { return vector[0]; }

        /// <summary>Stores the elements in destination[index] and up. The array must have Count elements from there.</summary>
        public static void CopyTo<T>(this Vector512<T> vector, T[] destination, int index) where T : struct { vector.Store(destination, index); }

        public static void CopyTo<T>(this Vector512<T> vector, T[] destination) where T : struct { vector.Store(destination, 0); }

        public static Vector512<T> Add<T>(Vector512<T> left, Vector512<T> right) where T : struct { return left + right; }
        public static Vector512<T> Subtract<T>(Vector512<T> left, Vector512<T> right) where T : struct { return left - right; }
        public static Vector512<T> Multiply<T>(Vector512<T> left, Vector512<T> right) where T : struct { return left * right; }
        public static Vector512<T> Multiply<T>(Vector512<T> left, T right) where T : struct { return left * right; }
        public static Vector512<T> Multiply<T>(T left, Vector512<T> right) where T : struct { return left * right; }
        public static Vector512<T> Divide<T>(Vector512<T> left, Vector512<T> right) where T : struct { return left / right; }
        public static Vector512<T> Divide<T>(Vector512<T> left, T right) where T : struct { return left / right; }
        public static Vector512<T> Negate<T>(Vector512<T> value) where T : struct { return -value; }
        public static Vector512<T> BitwiseAnd<T>(Vector512<T> left, Vector512<T> right) where T : struct { return left & right; }
        public static Vector512<T> BitwiseOr<T>(Vector512<T> left, Vector512<T> right) where T : struct { return left | right; }
        public static Vector512<T> Xor<T>(Vector512<T> left, Vector512<T> right) where T : struct { return left ^ right; }
        public static Vector512<T> OnesComplement<T>(Vector512<T> value) where T : struct { return ~value; }

        /// <summary>left &amp; ~right</summary>
        [CS2X.Native("cs2x_vector512_{T}_and_not")]
        public static extern Vector512<T> AndNot<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        /// <summary>The bits of left where the bits of condition are set and the bits of right where they are not.</summary>
        [CS2X.Native("cs2x_vector512_{T}_conditional_select")]
        public static extern Vector512<T> ConditionalSelect<T>(Vector512<T> condition, Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_equals")]
        public static extern Vector512<T> Equals<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_equals_all")]
        public static extern bool EqualsAll<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_equals_any")]
        public static extern bool EqualsAny<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_less_than")]
        public static extern Vector512<T> LessThan<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_less_than_all")]
        public static extern bool LessThanAll<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_less_than_any")]
        public static extern bool LessThanAny<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_less_than_or_equal")]
        public static extern Vector512<T> LessThanOrEqual<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_less_than_or_equal_all")]
        public static extern bool LessThanOrEqualAll<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_less_than_or_equal_any")]
        public static extern bool LessThanOrEqualAny<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_greater_than")]
        public static extern Vector512<T> GreaterThan<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_greater_than_all")]
        public static extern bool GreaterThanAll<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_greater_than_any")]
        public static extern bool GreaterThanAny<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_greater_than_or_equal")]
        public static extern Vector512<T> GreaterThanOrEqual<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_greater_than_or_equal_all")]
        public static extern bool GreaterThanOrEqualAll<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_greater_than_or_equal_any")]
        public static extern bool GreaterThanOrEqualAny<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector512_{T}_min")]
        public static extern Vector512<T> Min<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector512_{T}_max")]
        public static extern Vector512<T> Max<T>(Vector512<T> left, Vector512<T> right) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_abs")]
        public static extern Vector512<T> Abs<T>(Vector512<T> value) where T : struct;

        [CS2X.Native("cs2x_vector512_{T}_square_root")]
        public static extern Vector512<T> Sqrt<T>(Vector512<T> value) where T : struct;

        /// <summary>The elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector512_{T}_sum")]
        public static extern T Sum<T>(Vector512<T> value) where T : struct;

        /// <summary>The products of the elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector512_{T}_dot")]
        public static extern T Dot<T>(Vector512<T> left, Vector512<T> right) where T : struct;
    }
}

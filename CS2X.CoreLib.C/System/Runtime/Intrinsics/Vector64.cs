using System.Collections.Generic;

#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Runtime.Intrinsics
{
    // Vector64<T>: 64 bits of elements of one primitive number type that are computed with
    // together. T is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a
    // Vector64<T> of anything else is a build error.
    //
    // The type and all its operations are native code (Native/cs2x_vectors.h), which a program
    // gets only when it uses the type. "{T}" in a native name stands for the element type, so
    // Vector64<float> is the C type cs2x_vector64_single and its + is the C function
    // cs2x_vector64_single_add. What the vector is in C is decided there, by the platform, the
    // C compiler and the options of the build ("cs2x --simd-level", "cs2x --simd-vector64",
    // "cs2x --no-simd"): half a SIMD register, or a struct of the elements.
    // The C# here and the C generated from it are the same in every case, and so is every result.
    //
    // A vector is a value type and no object, so it has no Equals(object).

    [CS2X.Native("cs2x_vector64_{T}")]
    [CS2X.NativeFeature("vectors-64")]
    public struct Vector64<T> where T : struct
    {
        /// <summary>The number of elements of a vector.</summary>
        public static extern int Count { [CS2X.Native("cs2x_vector64_{T}_count")] get; }

        public static extern Vector64<T> Zero { [CS2X.Native("cs2x_vector64_{T}_zero")] get; }

        public static extern Vector64<T> One { [CS2X.Native("cs2x_vector64_{T}_one")] get; }

        public static extern Vector64<T> AllBitsSet { [CS2X.Native("cs2x_vector64_{T}_all_bits_set")] get; }

        public extern T this[int index] { [CS2X.Native("cs2x_vector64_{T}_get_element")] get; }

        // What Vector64.CopyTo calls: the native function takes the vector by its address.
        [CS2X.Native("cs2x_vector64_{T}_copy_to")]
        internal extern void Store(T[] destination, int index);

        [CS2X.Native("cs2x_vector64_{T}_add")]
        public static extern Vector64<T> operator +(Vector64<T> left, Vector64<T> right);

        [CS2X.Native("cs2x_vector64_{T}_subtract")]
        public static extern Vector64<T> operator -(Vector64<T> left, Vector64<T> right);

        [CS2X.Native("cs2x_vector64_{T}_multiply")]
        public static extern Vector64<T> operator *(Vector64<T> left, Vector64<T> right);

        public static Vector64<T> operator *(Vector64<T> left, T right)
        {
            return left * Vector64.Create(right);
        }

        public static Vector64<T> operator *(T left, Vector64<T> right)
        {
            return Vector64.Create(left) * right;
        }

        [CS2X.Native("cs2x_vector64_{T}_divide")]
        public static extern Vector64<T> operator /(Vector64<T> left, Vector64<T> right);

        public static Vector64<T> operator /(Vector64<T> left, T right)
        {
            return left / Vector64.Create(right);
        }

        [CS2X.Native("cs2x_vector64_{T}_negate")]
        public static extern Vector64<T> operator -(Vector64<T> value);

        [CS2X.Native("cs2x_vector64_{T}_bitwise_and")]
        public static extern Vector64<T> operator &(Vector64<T> left, Vector64<T> right);

        [CS2X.Native("cs2x_vector64_{T}_bitwise_or")]
        public static extern Vector64<T> operator |(Vector64<T> left, Vector64<T> right);

        [CS2X.Native("cs2x_vector64_{T}_xor")]
        public static extern Vector64<T> operator ^(Vector64<T> left, Vector64<T> right);

        [CS2X.Native("cs2x_vector64_{T}_ones_complement")]
        public static extern Vector64<T> operator ~(Vector64<T> value);

        /// <summary>True when every element equals the element of the other vector.</summary>
        [CS2X.Native("cs2x_vector64_{T}_equals_all")]
        public static extern bool operator ==(Vector64<T> left, Vector64<T> right);

        public static bool operator !=(Vector64<T> left, Vector64<T> right)
        {
            return !(left == right);
        }

        public bool Equals(Vector64<T> other)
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

    // How a Vector64<T> is made, and its operations that are not operators. The comparisons
    // give a vector with all bits of an element set where the comparison holds and no bit set
    // where it does not, which is what ConditionalSelect takes; "All" and "Any" give a bool for
    // the whole vector.
    [CS2X.NativeFeature("vectors-64")]
    public static class Vector64
    {
        /// <summary>True when a Vector64 is computed in a SIMD register in this build.</summary>
        public static extern bool IsHardwareAccelerated { [CS2X.Native("cs2x_vector64_is_hardware_accelerated")] get; }

        /// <summary>A vector with every element set to the value.</summary>
        [CS2X.Native("cs2x_vector64_{T}_create")]
        public static extern Vector64<T> Create<T>(T value) where T : struct;

        /// <summary>A vector of the elements values[index] and up. The array must have Count elements from there.</summary>
        [CS2X.Native("cs2x_vector64_{T}_from_array")]
        public static extern Vector64<T> Create<T>(T[] values, int index) where T : struct;

        /// <summary>A vector of the first Count elements of the array.</summary>
        public static Vector64<T> Create<T>(T[] values) where T : struct { return Create(values, 0); }

        public static T GetElement<T>(this Vector64<T> vector, int index) where T : struct { return vector[index]; }

        /// <summary>The vector with one element replaced.</summary>
        [CS2X.Native("cs2x_vector64_{T}_with_element")]
        public static extern Vector64<T> WithElement<T>(this Vector64<T> vector, int index, T value) where T : struct;

        /// <summary>The first element.</summary>
        public static T ToScalar<T>(this Vector64<T> vector) where T : struct { return vector[0]; }

        /// <summary>Stores the elements in destination[index] and up. The array must have Count elements from there.</summary>
        public static void CopyTo<T>(this Vector64<T> vector, T[] destination, int index) where T : struct { vector.Store(destination, index); }

        public static void CopyTo<T>(this Vector64<T> vector, T[] destination) where T : struct { vector.Store(destination, 0); }

        public static Vector64<T> Add<T>(Vector64<T> left, Vector64<T> right) where T : struct { return left + right; }
        public static Vector64<T> Subtract<T>(Vector64<T> left, Vector64<T> right) where T : struct { return left - right; }
        public static Vector64<T> Multiply<T>(Vector64<T> left, Vector64<T> right) where T : struct { return left * right; }
        public static Vector64<T> Multiply<T>(Vector64<T> left, T right) where T : struct { return left * right; }
        public static Vector64<T> Multiply<T>(T left, Vector64<T> right) where T : struct { return left * right; }
        public static Vector64<T> Divide<T>(Vector64<T> left, Vector64<T> right) where T : struct { return left / right; }
        public static Vector64<T> Divide<T>(Vector64<T> left, T right) where T : struct { return left / right; }
        public static Vector64<T> Negate<T>(Vector64<T> value) where T : struct { return -value; }
        public static Vector64<T> BitwiseAnd<T>(Vector64<T> left, Vector64<T> right) where T : struct { return left & right; }
        public static Vector64<T> BitwiseOr<T>(Vector64<T> left, Vector64<T> right) where T : struct { return left | right; }
        public static Vector64<T> Xor<T>(Vector64<T> left, Vector64<T> right) where T : struct { return left ^ right; }
        public static Vector64<T> OnesComplement<T>(Vector64<T> value) where T : struct { return ~value; }

        /// <summary>left &amp; ~right</summary>
        [CS2X.Native("cs2x_vector64_{T}_and_not")]
        public static extern Vector64<T> AndNot<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        /// <summary>The bits of left where the bits of condition are set and the bits of right where they are not.</summary>
        [CS2X.Native("cs2x_vector64_{T}_conditional_select")]
        public static extern Vector64<T> ConditionalSelect<T>(Vector64<T> condition, Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_equals")]
        public static extern Vector64<T> Equals<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_equals_all")]
        public static extern bool EqualsAll<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_equals_any")]
        public static extern bool EqualsAny<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_less_than")]
        public static extern Vector64<T> LessThan<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_less_than_all")]
        public static extern bool LessThanAll<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_less_than_any")]
        public static extern bool LessThanAny<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_less_than_or_equal")]
        public static extern Vector64<T> LessThanOrEqual<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_less_than_or_equal_all")]
        public static extern bool LessThanOrEqualAll<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_less_than_or_equal_any")]
        public static extern bool LessThanOrEqualAny<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_greater_than")]
        public static extern Vector64<T> GreaterThan<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_greater_than_all")]
        public static extern bool GreaterThanAll<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_greater_than_any")]
        public static extern bool GreaterThanAny<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_greater_than_or_equal")]
        public static extern Vector64<T> GreaterThanOrEqual<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_greater_than_or_equal_all")]
        public static extern bool GreaterThanOrEqualAll<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_greater_than_or_equal_any")]
        public static extern bool GreaterThanOrEqualAny<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector64_{T}_min")]
        public static extern Vector64<T> Min<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector64_{T}_max")]
        public static extern Vector64<T> Max<T>(Vector64<T> left, Vector64<T> right) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_abs")]
        public static extern Vector64<T> Abs<T>(Vector64<T> value) where T : struct;

        [CS2X.Native("cs2x_vector64_{T}_square_root")]
        public static extern Vector64<T> Sqrt<T>(Vector64<T> value) where T : struct;

        /// <summary>The elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector64_{T}_sum")]
        public static extern T Sum<T>(Vector64<T> value) where T : struct;

        /// <summary>The products of the elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector64_{T}_dot")]
        public static extern T Dot<T>(Vector64<T> left, Vector64<T> right) where T : struct;
    }
}

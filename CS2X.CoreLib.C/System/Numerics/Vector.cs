using System.Collections.Generic;

#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // Vector<T>: a fixed number of elements of one primitive number type that are computed with
    // together. T is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a
    // Vector<T> of anything else is a build error.
    //
    // The type and all its operations are native code (Native/cs2x_vectors.h), which a program
    // gets only when it uses one of the vector types. "{T}" in a native name stands for the
    // element type, so Vector<float> is the C type cs2x_vector_single and its + is the C function
    // cs2x_vector_single_add. What a vector is in C is decided there, by the platform, the C
    // compiler and the options of the build: a SIMD register on x64, a struct of the elements
    // everywhere else and with "cs2x --no-simd". The C# here and the C generated from it are the
    // same in both cases.
    //
    // A vector is as wide as the SIMD registers of the instruction set the build gives it: 128
    // bits unless the build says otherwise, 256 bits with AVX2 and 512 bits with AVX-512
    // ("cs2x --simd-level", "cs2x --simd-vector"). Count is a constant of the build. (In .NET a
    // vector is as wide as the processor the program happens to run on allows.)
    //
    // A vector is a value type and no object, so it has no Equals(object).

    [CS2X.Native("cs2x_vector_{T}")]
    [CS2X.NativeFeature("vectors-t")]
    public struct Vector<T> where T : struct
    {
        /// <summary>The number of elements of a vector.</summary>
        public static extern int Count { [CS2X.Native("cs2x_vector_{T}_count")] get; }

        public static extern Vector<T> Zero { [CS2X.Native("cs2x_vector_{T}_zero")] get; }

        public static extern Vector<T> One { [CS2X.Native("cs2x_vector_{T}_one")] get; }

        public static extern Vector<T> AllBitsSet { [CS2X.Native("cs2x_vector_{T}_all_bits_set")] get; }

        /// <summary>A vector with every element set to the value.</summary>
        [CS2X.Native("cs2x_vector_{T}_create")]
        public extern Vector(T value);

        /// <summary>A vector of the elements values[index] and up. The array must have Count elements from there.</summary>
        [CS2X.Native("cs2x_vector_{T}_from_array")]
        public extern Vector(T[] values, int index);

        /// <summary>A vector of the first Count elements of the array.</summary>
        public Vector(T[] values)
        {
            this = new Vector<T>(values, 0);
        }

        public extern T this[int index] { [CS2X.Native("cs2x_vector_{T}_get_element")] get; }

        /// <summary>Stores the elements in destination[index] and up. The array must have Count elements from there.</summary>
        [CS2X.Native("cs2x_vector_{T}_copy_to")]
        public extern void CopyTo(T[] destination, int index);

        public void CopyTo(T[] destination)
        {
            CopyTo(destination, 0);
        }

        [CS2X.Native("cs2x_vector_{T}_add")]
        public static extern Vector<T> operator +(Vector<T> left, Vector<T> right);

        [CS2X.Native("cs2x_vector_{T}_subtract")]
        public static extern Vector<T> operator -(Vector<T> left, Vector<T> right);

        [CS2X.Native("cs2x_vector_{T}_multiply")]
        public static extern Vector<T> operator *(Vector<T> left, Vector<T> right);

        public static Vector<T> operator *(Vector<T> left, T right)
        {
            return left * new Vector<T>(right);
        }

        public static Vector<T> operator *(T left, Vector<T> right)
        {
            return new Vector<T>(left) * right;
        }

        [CS2X.Native("cs2x_vector_{T}_divide")]
        public static extern Vector<T> operator /(Vector<T> left, Vector<T> right);

        public static Vector<T> operator /(Vector<T> left, T right)
        {
            return left / new Vector<T>(right);
        }

        [CS2X.Native("cs2x_vector_{T}_negate")]
        public static extern Vector<T> operator -(Vector<T> value);

        [CS2X.Native("cs2x_vector_{T}_bitwise_and")]
        public static extern Vector<T> operator &(Vector<T> left, Vector<T> right);

        [CS2X.Native("cs2x_vector_{T}_bitwise_or")]
        public static extern Vector<T> operator |(Vector<T> left, Vector<T> right);

        [CS2X.Native("cs2x_vector_{T}_xor")]
        public static extern Vector<T> operator ^(Vector<T> left, Vector<T> right);

        [CS2X.Native("cs2x_vector_{T}_ones_complement")]
        public static extern Vector<T> operator ~(Vector<T> value);

        /// <summary>True when every element equals the element of the other vector.</summary>
        [CS2X.Native("cs2x_vector_{T}_equals_all")]
        public static extern bool operator ==(Vector<T> left, Vector<T> right);

        public static bool operator !=(Vector<T> left, Vector<T> right)
        {
            return !(left == right);
        }

        public bool Equals(Vector<T> other)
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

    // The operations on Vector<T> that are not operators. The comparisons give a vector with all
    // bits of an element set where the comparison holds and no bit set where it does not, which
    // is what ConditionalSelect takes; "All" and "Any" give a bool for the whole vector.
    [CS2X.NativeFeature("vectors-t")]
    public static class Vector
    {
        /// <summary>True when vectors are computed with SIMD instructions in this build.</summary>
        public static extern bool IsHardwareAccelerated { [CS2X.Native("cs2x_vector_is_hardware_accelerated")] get; }

        public static Vector<T> Add<T>(Vector<T> left, Vector<T> right) where T : struct { return left + right; }
        public static Vector<T> Subtract<T>(Vector<T> left, Vector<T> right) where T : struct { return left - right; }
        public static Vector<T> Multiply<T>(Vector<T> left, Vector<T> right) where T : struct { return left * right; }
        public static Vector<T> Multiply<T>(Vector<T> left, T right) where T : struct { return left * right; }
        public static Vector<T> Multiply<T>(T left, Vector<T> right) where T : struct { return left * right; }
        public static Vector<T> Divide<T>(Vector<T> left, Vector<T> right) where T : struct { return left / right; }
        public static Vector<T> Divide<T>(Vector<T> left, T right) where T : struct { return left / right; }
        public static Vector<T> Negate<T>(Vector<T> value) where T : struct { return -value; }
        public static Vector<T> BitwiseAnd<T>(Vector<T> left, Vector<T> right) where T : struct { return left & right; }
        public static Vector<T> BitwiseOr<T>(Vector<T> left, Vector<T> right) where T : struct { return left | right; }
        public static Vector<T> Xor<T>(Vector<T> left, Vector<T> right) where T : struct { return left ^ right; }
        public static Vector<T> OnesComplement<T>(Vector<T> value) where T : struct { return ~value; }

        /// <summary>left &amp; ~right</summary>
        [CS2X.Native("cs2x_vector_{T}_and_not")]
        public static extern Vector<T> AndNot<T>(Vector<T> left, Vector<T> right) where T : struct;

        /// <summary>The bits of left where the bits of condition are set and the bits of right where they are not.</summary>
        [CS2X.Native("cs2x_vector_{T}_conditional_select")]
        public static extern Vector<T> ConditionalSelect<T>(Vector<T> condition, Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_equals")]
        public static extern Vector<T> Equals<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_equals_all")]
        public static extern bool EqualsAll<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_equals_any")]
        public static extern bool EqualsAny<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_less_than")]
        public static extern Vector<T> LessThan<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_less_than_all")]
        public static extern bool LessThanAll<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_less_than_any")]
        public static extern bool LessThanAny<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_less_than_or_equal")]
        public static extern Vector<T> LessThanOrEqual<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_less_than_or_equal_all")]
        public static extern bool LessThanOrEqualAll<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_less_than_or_equal_any")]
        public static extern bool LessThanOrEqualAny<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_greater_than")]
        public static extern Vector<T> GreaterThan<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_greater_than_all")]
        public static extern bool GreaterThanAll<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_greater_than_any")]
        public static extern bool GreaterThanAny<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_greater_than_or_equal")]
        public static extern Vector<T> GreaterThanOrEqual<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_greater_than_or_equal_all")]
        public static extern bool GreaterThanOrEqualAll<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_greater_than_or_equal_any")]
        public static extern bool GreaterThanOrEqualAny<T>(Vector<T> left, Vector<T> right) where T : struct;

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector_{T}_min")]
        public static extern Vector<T> Min<T>(Vector<T> left, Vector<T> right) where T : struct;

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        [CS2X.Native("cs2x_vector_{T}_max")]
        public static extern Vector<T> Max<T>(Vector<T> left, Vector<T> right) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_abs")]
        public static extern Vector<T> Abs<T>(Vector<T> value) where T : struct;

        [CS2X.Native("cs2x_vector_{T}_square_root")]
        public static extern Vector<T> SquareRoot<T>(Vector<T> value) where T : struct;

        /// <summary>The elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector_{T}_sum")]
        public static extern T Sum<T>(Vector<T> value) where T : struct;

        /// <summary>The products of the elements added up, from the first to the last.</summary>
        [CS2X.Native("cs2x_vector_{T}_dot")]
        public static extern T Dot<T>(Vector<T> left, Vector<T> right) where T : struct;

        /// <summary>The vector with one element replaced.</summary>
        [CS2X.Native("cs2x_vector_{T}_with_element")]
        public static extern Vector<T> WithElement<T>(Vector<T> vector, int index, T value) where T : struct;

        /// <summary>The four floats as a Vector&lt;float&gt;, with zeros after them where it has more elements.</summary>
        [CS2X.Native("cs2x_vector4_as_vector")]
        public static extern Vector<float> AsVector(Vector4 value);

        /// <summary>The first four floats as a Vector4.</summary>
        [CS2X.Native("cs2x_vector_as_vector4")]
        public static extern Vector4 AsVector4(Vector<float> value);
    }
}

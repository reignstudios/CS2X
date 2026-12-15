#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Runtime.Intrinsics
{
    // Vector128<T>: 128 bits of elements of one primitive number type that are computed with
    // together. T is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a
    // Vector128<T> of anything else is a build error.
    //
    // Computed in C# (CS2X.VectorElements): this target has no SIMD instructions for it. The
    // vector is an array of its elements that is never changed, so copying a vector copies a
    // reference, and every operation makes a new array.
    //
    // A vector is a value type and no object, so it has no Equals(object).
    [CS2X.NumericTypeArguments]
    public struct Vector128<T> where T : struct
    {
        // Null in a vector that nothing was assigned to (default(Vector128<T>)), which is the vector of zeros.
        private T[] _elements;

        /// <summary>The vector that has this array as its elements. The array is not changed afterwards.</summary>
        internal static Vector128<T> Of(T[] elements)
        {
            Vector128<T> vector = default(Vector128<T>);
            vector._elements = elements;
            return vector;
        }

        internal T[] Elements
        {
            get { return _elements != null ? _elements : new T[Count]; }
        }

        /// <summary>The number of elements of a vector.</summary>
        public static int Count { get { return 16 / CS2X.Numeric<T>.Size; } }

        public static Vector128<T> Zero { get { return Of(new T[Count]); } }

        public static Vector128<T> One { get { return Of(CS2X.VectorElements.Create(Count, CS2X.Numeric<T>.FromInt32(1))); } }

        public static Vector128<T> AllBitsSet { get { return Of(CS2X.VectorElements.Create(Count, CS2X.Numeric<T>.AllBitsSet)); } }

        public T this[int index] { get { return Elements[index]; } }

        public static Vector128<T> operator +(Vector128<T> left, Vector128<T> right) { return Of(CS2X.VectorElements.Add(left.Elements, right.Elements)); }

        public static Vector128<T> operator -(Vector128<T> left, Vector128<T> right) { return Of(CS2X.VectorElements.Subtract(left.Elements, right.Elements)); }

        public static Vector128<T> operator *(Vector128<T> left, Vector128<T> right) { return Of(CS2X.VectorElements.Multiply(left.Elements, right.Elements)); }

        public static Vector128<T> operator *(Vector128<T> left, T right) { return Of(CS2X.VectorElements.Multiply(left.Elements, CS2X.VectorElements.Create(Count, right))); }

        public static Vector128<T> operator *(T left, Vector128<T> right) { return Of(CS2X.VectorElements.Multiply(CS2X.VectorElements.Create(Count, left), right.Elements)); }

        public static Vector128<T> operator /(Vector128<T> left, Vector128<T> right) { return Of(CS2X.VectorElements.Divide(left.Elements, right.Elements)); }

        public static Vector128<T> operator /(Vector128<T> left, T right) { return Of(CS2X.VectorElements.Divide(left.Elements, CS2X.VectorElements.Create(Count, right))); }

        public static Vector128<T> operator -(Vector128<T> value) { return Of(CS2X.VectorElements.Negate(value.Elements)); }

        public static Vector128<T> operator &(Vector128<T> left, Vector128<T> right) { return Of(CS2X.VectorElements.And(left.Elements, right.Elements)); }

        public static Vector128<T> operator |(Vector128<T> left, Vector128<T> right) { return Of(CS2X.VectorElements.Or(left.Elements, right.Elements)); }

        public static Vector128<T> operator ^(Vector128<T> left, Vector128<T> right) { return Of(CS2X.VectorElements.Xor(left.Elements, right.Elements)); }

        public static Vector128<T> operator ~(Vector128<T> value) { return Of(CS2X.VectorElements.Not(value.Elements)); }

        /// <summary>True when every element equals the element of the other vector.</summary>
        public static bool operator ==(Vector128<T> left, Vector128<T> right) { return CS2X.VectorElements.EqualAll(left.Elements, right.Elements); }

        public static bool operator !=(Vector128<T> left, Vector128<T> right) { return !CS2X.VectorElements.EqualAll(left.Elements, right.Elements); }

        public bool Equals(Vector128<T> other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            return CS2X.VectorElements.HashCode(Elements);
        }

        public override string ToString()
        {
            return CS2X.VectorElements.Text(Elements);
        }
    }

    // How a Vector128<T> is made, and its operations that are not operators. The comparisons
    // give a vector with all bits of an element set where the comparison holds and no bit set
    // where it does not, which is what ConditionalSelect takes; "All" and "Any" give a bool for
    // the whole vector.
    public static class Vector128
    {
        /// <summary>False: this target computes a vector element by element.</summary>
        public static bool IsHardwareAccelerated { get { return false; } }

        /// <summary>A vector with every element set to the value.</summary>
        public static Vector128<T> Create<T>(T value) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Create(Vector128<T>.Count, value)); }

        /// <summary>A vector of the elements values[index] and up. The array must have Count elements from there.</summary>
        public static Vector128<T> Create<T>(T[] values, int index) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.FromArray(Vector128<T>.Count, values, index)); }

        /// <summary>A vector of the first Count elements of the array.</summary>
        public static Vector128<T> Create<T>(T[] values) where T : struct { return Create(values, 0); }

        /// <summary>A vector of the elements of two vectors of half the width, one after the other.</summary>
        public static Vector128<T> Create<T>(Vector64<T> lower, Vector64<T> upper) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Join(lower.Elements, upper.Elements)); }

        /// <summary>The first half of the elements.</summary>
        public static Vector64<T> GetLower<T>(this Vector128<T> vector) where T : struct { return Vector64<T>.Of(CS2X.VectorElements.Half(vector.Elements, 0)); }

        /// <summary>The second half of the elements.</summary>
        public static Vector64<T> GetUpper<T>(this Vector128<T> vector) where T : struct { return Vector64<T>.Of(CS2X.VectorElements.Half(vector.Elements, Vector64<T>.Count)); }

        public static T GetElement<T>(this Vector128<T> vector, int index) where T : struct { return vector[index]; }

        /// <summary>The vector with one element replaced.</summary>
        public static Vector128<T> WithElement<T>(this Vector128<T> vector, int index, T value) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.WithElement(vector.Elements, index, value)); }

        /// <summary>The first element.</summary>
        public static T ToScalar<T>(this Vector128<T> vector) where T : struct { return vector[0]; }

        /// <summary>Stores the elements in destination[index] and up. The array must have Count elements from there.</summary>
        public static void CopyTo<T>(this Vector128<T> vector, T[] destination, int index) where T : struct { CS2X.VectorElements.CopyTo(vector.Elements, destination, index); }

        public static void CopyTo<T>(this Vector128<T> vector, T[] destination) where T : struct { CS2X.VectorElements.CopyTo(vector.Elements, destination, 0); }

        public static Vector128<T> Add<T>(Vector128<T> left, Vector128<T> right) where T : struct { return left + right; }
        public static Vector128<T> Subtract<T>(Vector128<T> left, Vector128<T> right) where T : struct { return left - right; }
        public static Vector128<T> Multiply<T>(Vector128<T> left, Vector128<T> right) where T : struct { return left * right; }
        public static Vector128<T> Multiply<T>(Vector128<T> left, T right) where T : struct { return left * right; }
        public static Vector128<T> Multiply<T>(T left, Vector128<T> right) where T : struct { return left * right; }
        public static Vector128<T> Divide<T>(Vector128<T> left, Vector128<T> right) where T : struct { return left / right; }
        public static Vector128<T> Divide<T>(Vector128<T> left, T right) where T : struct { return left / right; }
        public static Vector128<T> Negate<T>(Vector128<T> value) where T : struct { return -value; }
        public static Vector128<T> BitwiseAnd<T>(Vector128<T> left, Vector128<T> right) where T : struct { return left & right; }
        public static Vector128<T> BitwiseOr<T>(Vector128<T> left, Vector128<T> right) where T : struct { return left | right; }
        public static Vector128<T> Xor<T>(Vector128<T> left, Vector128<T> right) where T : struct { return left ^ right; }
        public static Vector128<T> OnesComplement<T>(Vector128<T> value) where T : struct { return ~value; }

        /// <summary>left &amp; ~right</summary>
        public static Vector128<T> AndNot<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.AndNot(left.Elements, right.Elements)); }

        /// <summary>The bits of left where the bits of condition are set and the bits of right where they are not.</summary>
        public static Vector128<T> ConditionalSelect<T>(Vector128<T> condition, Vector128<T> left, Vector128<T> right) where T : struct
        {
            return Vector128<T>.Of(CS2X.VectorElements.Select(condition.Elements, left.Elements, right.Elements));
        }

        public static Vector128<T> Equals<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Equal(left.Elements, right.Elements)); }
        public static bool EqualsAll<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.EqualAll(left.Elements, right.Elements); }
        public static bool EqualsAny<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.EqualAny(left.Elements, right.Elements); }

        public static Vector128<T> LessThan<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Less(left.Elements, right.Elements)); }
        public static bool LessThanAll<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessAll(left.Elements, right.Elements); }
        public static bool LessThanAny<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessAny(left.Elements, right.Elements); }

        public static Vector128<T> LessThanOrEqual<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.LessOrEqual(left.Elements, right.Elements)); }
        public static bool LessThanOrEqualAll<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAll(left.Elements, right.Elements); }
        public static bool LessThanOrEqualAny<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAny(left.Elements, right.Elements); }

        public static Vector128<T> GreaterThan<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Less(right.Elements, left.Elements)); }
        public static bool GreaterThanAll<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessAll(right.Elements, left.Elements); }
        public static bool GreaterThanAny<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessAny(right.Elements, left.Elements); }

        public static Vector128<T> GreaterThanOrEqual<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.LessOrEqual(right.Elements, left.Elements)); }
        public static bool GreaterThanOrEqualAll<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAll(right.Elements, left.Elements); }
        public static bool GreaterThanOrEqualAny<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAny(right.Elements, left.Elements); }

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        public static Vector128<T> Min<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Min(left.Elements, right.Elements)); }

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        public static Vector128<T> Max<T>(Vector128<T> left, Vector128<T> right) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Max(left.Elements, right.Elements)); }

        public static Vector128<T> Abs<T>(Vector128<T> value) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Abs(value.Elements)); }

        /// <summary>The square root of each element: of an integer the root as a double, cut to an integer.</summary>
        public static Vector128<T> Sqrt<T>(Vector128<T> value) where T : struct { return Vector128<T>.Of(CS2X.VectorElements.Sqrt(value.Elements)); }

        /// <summary>The elements added up, from the first to the last.</summary>
        public static T Sum<T>(Vector128<T> value) where T : struct { return CS2X.VectorElements.Sum(value.Elements); }

        /// <summary>The products of the elements added up, from the first to the last.</summary>
        public static T Dot<T>(Vector128<T> left, Vector128<T> right) where T : struct { return CS2X.VectorElements.Dot(left.Elements, right.Elements); }
    }
}

#pragma warning disable CS0660 // == and != without Equals(object): a value type is no object in CS2X

namespace System.Numerics
{
    // Vector<T>: a fixed number of elements of one primitive number type that are computed with
    // together. T is sbyte, byte, short, ushort, int, uint, long, ulong, float or double; a
    // Vector<T> of anything else is a build error. A vector is 128 bits on this target, always.
    //
    // Computed in C# (CS2X.VectorElements): this target has no SIMD instructions for it. The
    // vector is an array of its elements that is never changed, so copying a vector copies a
    // reference, and every operation makes a new array.
    //
    // A vector is a value type and no object, so it has no Equals(object).
    [CS2X.NumericTypeArguments]
    public struct Vector<T> where T : struct
    {
        // Null in a vector that nothing was assigned to (default(Vector<T>)), which is the vector of zeros.
        private T[] _elements;

        /// <summary>The vector that has this array as its elements. The array is not changed afterwards.</summary>
        internal static Vector<T> Of(T[] elements)
        {
            Vector<T> vector = default(Vector<T>);
            vector._elements = elements;
            return vector;
        }

        internal T[] Elements
        {
            get { return _elements != null ? _elements : new T[Count]; }
        }

        /// <summary>The number of elements of a vector.</summary>
        public static int Count { get { return 16 / CS2X.Numeric<T>.Size; } }

        public static Vector<T> Zero { get { return Of(new T[Count]); } }

        public static Vector<T> One { get { return Of(CS2X.VectorElements.Create(Count, CS2X.Numeric<T>.FromInt32(1))); } }

        public static Vector<T> AllBitsSet { get { return Of(CS2X.VectorElements.Create(Count, CS2X.Numeric<T>.AllBitsSet)); } }

        /// <summary>A vector with every element set to the value.</summary>
        public Vector(T value)
        {
            _elements = CS2X.VectorElements.Create(Count, value);
        }

        /// <summary>A vector of the elements values[index] and up. The array must have Count elements from there.</summary>
        public Vector(T[] values, int index)
        {
            _elements = CS2X.VectorElements.FromArray(Count, values, index);
        }

        /// <summary>A vector of the first Count elements of the array.</summary>
        public Vector(T[] values)
        {
            _elements = CS2X.VectorElements.FromArray(Count, values, 0);
        }

        public T this[int index] { get { return Elements[index]; } }

        /// <summary>Stores the elements in destination[index] and up. The array must have Count elements from there.</summary>
        public void CopyTo(T[] destination, int index)
        {
            CS2X.VectorElements.CopyTo(Elements, destination, index);
        }

        public void CopyTo(T[] destination)
        {
            CS2X.VectorElements.CopyTo(Elements, destination, 0);
        }

        public static Vector<T> operator +(Vector<T> left, Vector<T> right) { return Of(CS2X.VectorElements.Add(left.Elements, right.Elements)); }

        public static Vector<T> operator -(Vector<T> left, Vector<T> right) { return Of(CS2X.VectorElements.Subtract(left.Elements, right.Elements)); }

        public static Vector<T> operator *(Vector<T> left, Vector<T> right) { return Of(CS2X.VectorElements.Multiply(left.Elements, right.Elements)); }

        public static Vector<T> operator *(Vector<T> left, T right) { return Of(CS2X.VectorElements.Multiply(left.Elements, CS2X.VectorElements.Create(Count, right))); }

        public static Vector<T> operator *(T left, Vector<T> right) { return Of(CS2X.VectorElements.Multiply(CS2X.VectorElements.Create(Count, left), right.Elements)); }

        public static Vector<T> operator /(Vector<T> left, Vector<T> right) { return Of(CS2X.VectorElements.Divide(left.Elements, right.Elements)); }

        public static Vector<T> operator /(Vector<T> left, T right) { return Of(CS2X.VectorElements.Divide(left.Elements, CS2X.VectorElements.Create(Count, right))); }

        public static Vector<T> operator -(Vector<T> value) { return Of(CS2X.VectorElements.Negate(value.Elements)); }

        public static Vector<T> operator &(Vector<T> left, Vector<T> right) { return Of(CS2X.VectorElements.And(left.Elements, right.Elements)); }

        public static Vector<T> operator |(Vector<T> left, Vector<T> right) { return Of(CS2X.VectorElements.Or(left.Elements, right.Elements)); }

        public static Vector<T> operator ^(Vector<T> left, Vector<T> right) { return Of(CS2X.VectorElements.Xor(left.Elements, right.Elements)); }

        public static Vector<T> operator ~(Vector<T> value) { return Of(CS2X.VectorElements.Not(value.Elements)); }

        /// <summary>True when every element equals the element of the other vector.</summary>
        public static bool operator ==(Vector<T> left, Vector<T> right) { return CS2X.VectorElements.EqualAll(left.Elements, right.Elements); }

        public static bool operator !=(Vector<T> left, Vector<T> right) { return !CS2X.VectorElements.EqualAll(left.Elements, right.Elements); }

        public bool Equals(Vector<T> other)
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

    // The operations on Vector<T> that are not operators. The comparisons give a vector with all
    // bits of an element set where the comparison holds and no bit set where it does not, which
    // is what ConditionalSelect takes; "All" and "Any" give a bool for the whole vector.
    public static class Vector
    {
        /// <summary>False: this target computes a vector element by element.</summary>
        public static bool IsHardwareAccelerated { get { return false; } }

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
        public static Vector<T> AndNot<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.AndNot(left.Elements, right.Elements)); }

        /// <summary>The bits of left where the bits of condition are set and the bits of right where they are not.</summary>
        public static Vector<T> ConditionalSelect<T>(Vector<T> condition, Vector<T> left, Vector<T> right) where T : struct
        {
            return Vector<T>.Of(CS2X.VectorElements.Select(condition.Elements, left.Elements, right.Elements));
        }

        public static Vector<T> Equals<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.Equal(left.Elements, right.Elements)); }
        public static bool EqualsAll<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.EqualAll(left.Elements, right.Elements); }
        public static bool EqualsAny<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.EqualAny(left.Elements, right.Elements); }

        public static Vector<T> LessThan<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.Less(left.Elements, right.Elements)); }
        public static bool LessThanAll<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessAll(left.Elements, right.Elements); }
        public static bool LessThanAny<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessAny(left.Elements, right.Elements); }

        public static Vector<T> LessThanOrEqual<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.LessOrEqual(left.Elements, right.Elements)); }
        public static bool LessThanOrEqualAll<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAll(left.Elements, right.Elements); }
        public static bool LessThanOrEqualAny<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAny(left.Elements, right.Elements); }

        public static Vector<T> GreaterThan<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.Less(right.Elements, left.Elements)); }
        public static bool GreaterThanAll<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessAll(right.Elements, left.Elements); }
        public static bool GreaterThanAny<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessAny(right.Elements, left.Elements); }

        public static Vector<T> GreaterThanOrEqual<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.LessOrEqual(right.Elements, left.Elements)); }
        public static bool GreaterThanOrEqualAll<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAll(right.Elements, left.Elements); }
        public static bool GreaterThanOrEqualAny<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.LessOrEqualAny(right.Elements, left.Elements); }

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        public static Vector<T> Min<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.Min(left.Elements, right.Elements)); }

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        public static Vector<T> Max<T>(Vector<T> left, Vector<T> right) where T : struct { return Vector<T>.Of(CS2X.VectorElements.Max(left.Elements, right.Elements)); }

        public static Vector<T> Abs<T>(Vector<T> value) where T : struct { return Vector<T>.Of(CS2X.VectorElements.Abs(value.Elements)); }

        /// <summary>The square root of each element: of an integer the root as a double, cut to an integer.</summary>
        public static Vector<T> SquareRoot<T>(Vector<T> value) where T : struct { return Vector<T>.Of(CS2X.VectorElements.Sqrt(value.Elements)); }

        /// <summary>The elements added up, from the first to the last.</summary>
        public static T Sum<T>(Vector<T> value) where T : struct { return CS2X.VectorElements.Sum(value.Elements); }

        /// <summary>The products of the elements added up, from the first to the last.</summary>
        public static T Dot<T>(Vector<T> left, Vector<T> right) where T : struct { return CS2X.VectorElements.Dot(left.Elements, right.Elements); }

        /// <summary>The vector with one element replaced.</summary>
        public static Vector<T> WithElement<T>(Vector<T> vector, int index, T value) where T : struct { return Vector<T>.Of(CS2X.VectorElements.WithElement(vector.Elements, index, value)); }

        /// <summary>The four floats as a Vector&lt;float&gt;.</summary>
        public static Vector<float> AsVector(Vector4 value)
        {
            float[] elements = new float[4];
            elements[0] = value.X;
            elements[1] = value.Y;
            elements[2] = value.Z;
            elements[3] = value.W;
            return Vector<float>.Of(elements);
        }

        /// <summary>The four floats as a Vector4.</summary>
        public static Vector4 AsVector4(Vector<float> value)
        {
            float[] elements = value.Elements;
            return new Vector4(elements[0], elements[1], elements[2], elements[3]);
        }
    }
}

using System;
using System.Collections.Generic;

namespace CS2X
{
    // The elements of the vector types of System.Numerics and System.Runtime.Intrinsics
    // (Vector<T> and Vector64<T> to Vector512<T>), computed in C#: this target has no SIMD
    // instructions, so a vector is an array of its elements and an operation is a loop over
    // them. An array is never changed once a vector has it, and every operation makes a new one.
    //
    // What a single element does is the operator of its type (CS2X.Numeric<T>). An integer
    // element is a value of its type and wraps around as in C#; a float and a double are the
    // numbers of this target ("Numbers on each target" in SPEC.md).
    //
    // A comparison gives the element with all bits set where it holds and the element 0 where
    // it does not. For float and double that element is NaN. BrightScript has nothing that gives
    // the bits of a Float or a Double, so "&", "|", "^" and "~" of vectors of float and double
    // elements are not there (an error where the program is built), and ConditionalSelect
    // takes whole elements for them: the left one where the condition is NaN, else the right one.
    internal static class VectorElements
    {
        // ---- Making and taking apart ---------------------------------------------------------

        public static T[] Create<T>(int count, T value) where T : struct
        {
            T[] result = new T[count];
            for (int i = 0; i < count; i++) result[i] = value;
            return result;
        }

        public static T[] FromArray<T>(int count, T[] values, int index) where T : struct
        {
            T[] result = new T[count];
            for (int i = 0; i < count; i++) result[i] = values[index + i];
            return result;
        }

        public static void CopyTo<T>(T[] elements, T[] destination, int index) where T : struct
        {
            for (int i = 0; i < elements.Length; i++) destination[index + i] = elements[i];
        }

        public static T[] WithElement<T>(T[] elements, int index, T value) where T : struct
        {
            T[] result = new T[elements.Length];
            for (int i = 0; i < result.Length; i++) result[i] = elements[i];
            result[index] = value;
            return result;
        }

        /// <summary>The elements of a vector of twice the width: the lower half, then the upper half.</summary>
        public static T[] Join<T>(T[] lower, T[] upper) where T : struct
        {
            int half = lower.Length;
            T[] result = new T[half * 2];
            for (int i = 0; i < half; i++)
            {
                result[i] = lower[i];
                result[half + i] = upper[i];
            }
            return result;
        }

        /// <summary>Half of the elements, from the given one on.</summary>
        public static T[] Half<T>(T[] elements, int start) where T : struct
        {
            T[] result = new T[elements.Length / 2];
            for (int i = 0; i < result.Length; i++) result[i] = elements[start + i];
            return result;
        }

        // ---- Arithmetic ----------------------------------------------------------------------

        public static T[] Add<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Add(left[i], right[i]);
            return result;
        }

        public static T[] Subtract<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Subtract(left[i], right[i]);
            return result;
        }

        public static T[] Multiply<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Multiply(left[i], right[i]);
            return result;
        }

        public static T[] Divide<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Divide(left[i], right[i]);
            return result;
        }

        public static T[] Negate<T>(T[] value) where T : struct
        {
            T[] result = new T[value.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Negate(value[i]);
            return result;
        }

        /// <summary>For each element "left &lt; right ? left : right".</summary>
        public static T[] Min<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Less(left[i], right[i]) ? left[i] : right[i];
            return result;
        }

        /// <summary>For each element "left &gt; right ? left : right".</summary>
        public static T[] Max<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Less(right[i], left[i]) ? left[i] : right[i];
            return result;
        }

        public static T[] Abs<T>(T[] value) where T : struct
        {
            T[] result = new T[value.Length];
            T zero = default(T);
            if (TypeTraits<T>.IsFloatingPoint)
            {
                // "+ 0" makes the 0 of a -0, which has no sign to lose in a comparison.
                for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Less(value[i], zero) ? Numeric<T>.Negate(value[i]) : Numeric<T>.Add(value[i], zero);
            }
            else
            {
                for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Less(value[i], zero) ? Numeric<T>.Negate(value[i]) : value[i];
            }
            return result;
        }

        /// <summary>Math.Sqrt of each element: of an integer the root as a double, cut to an integer.</summary>
        public static T[] Sqrt<T>(T[] value) where T : struct
        {
            T[] result = new T[value.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.FromDouble(Math.Sqrt(Numeric<T>.ToDouble(value[i])));
            return result;
        }

        /// <summary>The elements added up, from the first to the last.</summary>
        public static T Sum<T>(T[] value) where T : struct
        {
            T sum = default(T);
            for (int i = 0; i < value.Length; i++) sum = Numeric<T>.Add(sum, value[i]);
            return sum;
        }

        /// <summary>The products of the elements added up, from the first to the last.</summary>
        public static T Dot<T>(T[] left, T[] right) where T : struct
        {
            T sum = default(T);
            for (int i = 0; i < left.Length; i++) sum = Numeric<T>.Add(sum, Numeric<T>.Multiply(left[i], right[i]));
            return sum;
        }

        // ---- Comparisons ---------------------------------------------------------------------

        public static T[] Equal<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            T all = Numeric<T>.AllBitsSet;
            for (int i = 0; i < result.Length; i++)
            {
                if (Numeric<T>.Equal(left[i], right[i])) result[i] = all;
            }
            return result;
        }

        public static T[] Less<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            T all = Numeric<T>.AllBitsSet;
            for (int i = 0; i < result.Length; i++)
            {
                if (Numeric<T>.Less(left[i], right[i])) result[i] = all;
            }
            return result;
        }

        public static T[] LessOrEqual<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            T all = Numeric<T>.AllBitsSet;
            for (int i = 0; i < result.Length; i++)
            {
                if (Numeric<T>.LessOrEqual(left[i], right[i])) result[i] = all;
            }
            return result;
        }

        public static bool EqualAll<T>(T[] left, T[] right) where T : struct
        {
            for (int i = 0; i < left.Length; i++)
            {
                if (!Numeric<T>.Equal(left[i], right[i])) return false;
            }
            return true;
        }

        public static bool EqualAny<T>(T[] left, T[] right) where T : struct
        {
            for (int i = 0; i < left.Length; i++)
            {
                if (Numeric<T>.Equal(left[i], right[i])) return true;
            }
            return false;
        }

        public static bool LessAll<T>(T[] left, T[] right) where T : struct
        {
            for (int i = 0; i < left.Length; i++)
            {
                if (!Numeric<T>.Less(left[i], right[i])) return false;
            }
            return true;
        }

        public static bool LessAny<T>(T[] left, T[] right) where T : struct
        {
            for (int i = 0; i < left.Length; i++)
            {
                if (Numeric<T>.Less(left[i], right[i])) return true;
            }
            return false;
        }

        public static bool LessOrEqualAll<T>(T[] left, T[] right) where T : struct
        {
            for (int i = 0; i < left.Length; i++)
            {
                if (!Numeric<T>.LessOrEqual(left[i], right[i])) return false;
            }
            return true;
        }

        public static bool LessOrEqualAny<T>(T[] left, T[] right) where T : struct
        {
            for (int i = 0; i < left.Length; i++)
            {
                if (Numeric<T>.LessOrEqual(left[i], right[i])) return true;
            }
            return false;
        }

        // ---- Bits ----------------------------------------------------------------------------

        public static T[] And<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.And(left[i], right[i]);
            return result;
        }

        public static T[] Or<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Or(left[i], right[i]);
            return result;
        }

        public static T[] Xor<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Xor(left[i], right[i]);
            return result;
        }

        /// <summary>left &amp; ~right</summary>
        public static T[] AndNot<T>(T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.And(left[i], Numeric<T>.Not(right[i]));
            return result;
        }

        public static T[] Not<T>(T[] value) where T : struct
        {
            T[] result = new T[value.Length];
            for (int i = 0; i < result.Length; i++) result[i] = Numeric<T>.Not(value[i]);
            return result;
        }

        /// <summary>
        /// The bits of left where the bits of condition are set and the bits of right where they
        /// are not. For float and double: the left element where the condition is NaN (what a
        /// comparison gives where it holds), else the right element.
        /// </summary>
        public static T[] Select<T>(T[] condition, T[] left, T[] right) where T : struct
        {
            T[] result = new T[left.Length];
            if (TypeTraits<T>.IsFloatingPoint)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    result[i] = Numeric<T>.Equal(condition[i], condition[i]) ? right[i] : left[i];
                }
            }
            else
            {
                for (int i = 0; i < result.Length; i++)
                {
                    result[i] = Numeric<T>.Or(Numeric<T>.And(left[i], condition[i]), Numeric<T>.And(right[i], Numeric<T>.Not(condition[i])));
                }
            }
            return result;
        }

        // ---- What every value type has -------------------------------------------------------

        public static int HashCode<T>(T[] elements) where T : struct
        {
            uint hash = 0;
            for (int i = 0; i < elements.Length; i++) hash = (uint)(hash * 31 + (uint)EqualityComparer<T>.Default.GetHashCode(elements[i]));
            return (int)hash;
        }

        public static string Text<T>(T[] elements) where T : struct
        {
            string text = "<" + elements[0];
            for (int i = 1; i < elements.Length; i++) text = text + ", " + elements[i];
            return text + ">";
        }
    }
}

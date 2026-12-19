namespace System
{
    /// <summary>Base of all array types. An array is a Java array, and a variable of this type is a java.lang.Object.</summary>
    [CS2X.Native("java.lang.Object")]
    public abstract class Array
    {
        [CS2X.Native("java.lang.reflect.Array.getLength($0)")]
        public int Length { get; }

        /// <summary>Copies elements between two arrays of the same element type. The ranges may overlap.</summary>
#if CS2X_ARGUMENT_CHECKS
        [CS2X.Native("cs2x.runtime.Arrays.copyChecked")]
#else
        [CS2X.Native("cs2x.runtime.Arrays.copy")]
#endif
        public static extern void Copy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length);

        public static void Copy(Array sourceArray, Array destinationArray, int length)
        {
            Copy(sourceArray, 0, destinationArray, 0, length);
        }
        /// <summary>
        /// Gives the array <paramref name="newSize"/> elements: those it has stay, and new ones are
        /// zero or null. Unlike .NET, which always makes a new array and copies, the array is
        /// resized as Java resizes one: java.util.Arrays.copyOf, which makes a new array (a Java array has a fixed size) and for structs is a new array the values are copied into. So after the call every other reference to the array is one of
        /// two things, and code must not rely on which: a reference to the resized array, or a
        /// reference to an array that is no longer in use. Only the variable passed here is good
        /// to use afterwards.
        /// </summary>
        public static void Resize<T>(ref T[] array, int newSize)
        {
#if CS2X_ARGUMENT_CHECKS
            if (newSize < 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("newSize");
            }
#endif
            if (array == null)
            {
                array = new T[newSize];
                return;
            }
            int length = array.Length;
            if (newSize == length) return;
            T[] resized = (T[])CopyOf(array, newSize);
            if (resized == null)
            {
                // An array of structs holds an object for each element: a new array has its own, and gets the values.
                resized = new T[newSize];
                Copy(array, resized, length < newSize ? length : newSize);
            }
            array = resized;
        }

        [CS2X.Native("cs2x.runtime.Arrays.copyOf")]
        private static extern Array CopyOf(Array array, int newSize);

        /// <summary>
        /// A new array of the same type and length with the same elements: the values of an
        /// array of numbers or structs, and the references of an array of objects, which then
        /// refer to the same objects. It is the clone() of the Java array, and for an array of
        /// structs, which holds an object for each element, a copy of each value after it.
        /// </summary>
        [CS2X.Native("cs2x.runtime.Arrays.clone")]
        public extern object Clone();

        /// <summary>
        /// An array with no elements, the same one at every call for an element type, as in
        /// .NET. A program has one for each element type it asks for.
        /// </summary>
        public static T[] Empty<T>()
        {
            return EmptyArray<T>.Value;
        }
    }

    internal static class EmptyArray<T>
    {
        public static readonly T[] Value = new T[0];
    }

    /// <summary>Base of all delegate types. A delegate type is a Java interface, and a variable of this type is a java.lang.Object.</summary>
    [CS2X.Native("java.lang.Object")]
    public abstract class Delegate
    {
    }

    [CS2X.Native("java.lang.Object")]
    public abstract class MulticastDelegate : Delegate
    {
    }

    public delegate void Action();
    public delegate void Action<T>(T arg);
    public delegate void Action<T1, T2>(T1 arg1, T2 arg2);
    public delegate void Action<T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3);
    public delegate TResult Func<TResult>();
    public delegate TResult Func<T, TResult>(T arg);
    public delegate TResult Func<T1, T2, TResult>(T1 arg1, T2 arg2);
    public delegate TResult Func<T1, T2, T3, TResult>(T1 arg1, T2 arg2, T3 arg3);
    public delegate bool Predicate<T>(T obj);
    public delegate int Comparison<T>(T x, T y);
}

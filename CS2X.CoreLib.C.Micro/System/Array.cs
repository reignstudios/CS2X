namespace System
{
    /// <summary>Base of all array types. The layout is owned by the native runtime (cs2x_array).</summary>
    [CS2X.Native("cs2x_array")]
    public abstract class Array
    {
        [CS2X.Native("length")]
        public int Length { get; }

        /// <summary>Copies elements between two arrays of the same element type. The ranges may overlap.</summary>
        [CS2X.Native("cs2x_array_copy")]
        public static extern void Copy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length);

        public static void Copy(Array sourceArray, Array destinationArray, int length)
        {
            Copy(sourceArray, 0, destinationArray, 0, length);
        }

        /// <summary>
        /// Gives the array <paramref name="newSize"/> elements: those it has stay, and new ones are
        /// zero or null. Unlike .NET, which always makes a new array and copies, the array is
        /// resized by the garbage collector, as realloc does in C, and stays the same object
        /// wherever the collector has the room. So after the call every other reference to the
        /// array is one of two things, and code must not rely on which: a reference to the
        /// resized array, or a reference to an array that is no longer in use (with BoehmGC its
        /// memory is freed at once). Only the variable passed here is good to use afterwards.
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
            if (array.Length != newSize) array = (T[])ResizeNative(array, newSize);
        }

        [CS2X.Native("cs2x_array_resize")]
        private static extern Array ResizeNative(Array array, int newSize);

        /// <summary>
        /// A new array of the same type and length with the same elements: the values of an
        /// array of numbers or structs, and the references of an array of objects, which then
        /// refer to the same objects. It is one allocation and one copy of the memory.
        /// </summary>
        [CS2X.ReturnsNew]
        [CS2X.Native("cs2x_array_clone")]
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

    /// <summary>Base of all delegate types. The layout is owned by the native runtime (cs2x_delegate).</summary>
    [CS2X.Native("cs2x_delegate")]
    public abstract class Delegate
    {
    }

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

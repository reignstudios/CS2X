namespace System
{
    /// <summary>Base of all array types. An array is a roArray of BrightScript, for every element type.</summary>
    [CS2X.Native("roArray")]
    public abstract class Array
    {
        [CS2X.Native("$0.Count()")]
        public int Length { get; }

        /// <summary>Copies elements between two arrays of the same element type. The ranges may overlap.</summary>
#if CS2X_ARGUMENT_CHECKS
        [CS2X.Native("cs2x_array_copy_checked")]
#else
        [CS2X.Native("cs2x_array_copy")]
#endif
        public static extern void Copy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length);

        public static void Copy(Array sourceArray, Array destinationArray, int length)
        {
            Copy(sourceArray, 0, destinationArray, 0, length);
        }
        /// <summary>
        /// Gives the array <paramref name="newSize"/> elements: those it has stay, and new ones are
        /// zero or null. Unlike .NET, which always makes a new array and copies, the array is
        /// resized as BrightScript resizes a roArray, in place: Pop takes elements off its end and
        /// Append adds new ones. So after the call every other reference to the array is one of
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
            if (newSize < length) Truncate(array, newSize);
            else Extend(array, new T[newSize - length]);
        }

        [CS2X.Native("cs2x_array_truncate")]
        private static extern void Truncate(Array array, int newSize);

        [CS2X.Native("cs2x_array_extend")]
        private static extern void Extend(Array array, Array added);

        /// <summary>
        /// A new array of the same type and length with the same elements: the values of an
        /// array of numbers or structs, and the references of an array of objects, which then
        /// refer to the same objects. Where the call says what the array holds, the emitter
        /// names the function for it: cs2x_array_clone_plain, which appends the array to a new
        /// one, for numbers and references, and cs2x_array_clone_structs, which makes a new
        /// object for each struct. The function named here is for an array whose element type
        /// the call does not say.
        /// </summary>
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

    /// <summary>
    /// Base of all delegate types. BrightScript has no closure and no method bound to its
    /// object, so a delegate is an associative array with a function ("f") and what the
    /// function is called with ("t"): the object of a method, nothing for a static method.
    /// </summary>
    [CS2X.Native("roAssociativeArray")]
    public abstract class Delegate
    {
        /// <summary>
        /// True for a delegate that calls the same method of the same object, as "==" is. (A
        /// delegate of a method of a struct is only equal to itself.)
        /// </summary>
        [CS2X.Native("cs2x_delegate_eq")]
        public override extern bool Equals(object obj);

        [CS2X.Native("cs2x_object_hash")]
        public override extern int GetHashCode();
    }

    [CS2X.Native("roAssociativeArray")]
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

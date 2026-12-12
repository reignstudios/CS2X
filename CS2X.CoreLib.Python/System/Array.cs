namespace System
{
    /// <summary>Base of all array types. An array is a Python list, for every element type.</summary>
    [CS2X.Native("list")]
    public abstract class Array
    {
        [CS2X.Native("len($0)")]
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
    }

    /// <summary>Base of all delegate types. A delegate is a Python callable: a function, or a method bound to its object.</summary>
    [CS2X.Native("callable")]
    public abstract class Delegate
    {
        /// <summary>
        /// True for a delegate that calls the same method of the same object, as "==" is. (A
        /// delegate of a method of a struct or of a boxed value is only equal to itself.)
        /// </summary>
        [CS2X.Native("($0 == $1)")]
        public override extern bool Equals(object obj);

        [CS2X.Native("cs2x_hash32")]
        public override extern int GetHashCode();
    }

    [CS2X.Native("callable")]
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

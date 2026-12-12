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

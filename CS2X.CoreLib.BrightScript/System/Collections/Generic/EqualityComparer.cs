namespace System.Collections.Generic
{
    /// <summary>
    /// How two values of a type parameter are compared and hashed:
    /// "EqualityComparer&lt;T&gt;.Default.Equals(a, b)" and "EqualityComparer&lt;T&gt;.Default.GetHashCode(a)".
    /// A value type has no Equals(object) in CS2X, so this is what generic code uses to compare
    /// its items.
    ///
    /// There is no comparer object and nothing is boxed. The compiler writes each call for the
    /// type the calling method is compiled for:
    ///
    ///   a number or an enum    "==", and the hash of the number
    ///   a struct               the "bool Equals(T other)" and the "GetHashCode()" it declares;
    ///                          a struct without them is an error where it is compared or hashed
    ///   a nullable value       both flags, then the values
    ///   a class                object.Equals(a, b), and GetHashCode() of the object, 0 for null
    ///
    /// Default is null and is never used, and the two methods have no code of their own.
    /// </summary>
    public sealed class EqualityComparer<T>
    {
        private EqualityComparer()
        {
        }

        public static EqualityComparer<T> Default { get { return null; } }

        public extern bool Equals(T x, T y);

        public extern int GetHashCode(T obj);
    }
}

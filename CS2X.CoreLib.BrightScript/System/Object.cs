namespace System
{
    /// <summary>
    /// The root of the classes. An object of a class is an associative array of BrightScript with
    /// its fields and the table of its class. A string, an array and a delegate in a variable of
    /// this type are the BrightScript values themselves (a String, a roArray, an associative
    /// array with a function).
    /// </summary>
    public class Object
    {
        public Object()
        {
        }

        public virtual string ToString()
        {
            return GetTypeName(this);
        }

        public virtual bool Equals(object obj)
        {
            return ReferenceEquals(this, obj);
        }

        public virtual int GetHashCode()
        {
            return GetAddressHashCode(this);
        }

        public static bool ReferenceEquals(object objA, object objB)
        {
            return objA == objB;
        }

        public static bool Equals(object objA, object objB)
        {
            if (objA == objB) return true;
            if (objA == null || objB == null) return false;
            return objA.Equals(objB);
        }

        [CS2X.Native("!cs2x_type_name")]
        private static extern string GetTypeName(object value);

        [CS2X.Native("cs2x_object_hash")]
        private static extern int GetAddressHashCode(object value);
    }

    /// <summary>
    /// What C# names as the base of structs and enums. In CS2X a value type is not an object and
    /// has no base: it has the methods it declares and no other, it is never boxed, and no
    /// variable of this type or of System.Enum ever holds a value. Equals(object) belongs to
    /// classes only: no value type of the core library declares it, one a program declares is
    /// never compiled, and calling it on a value is an error.
    /// </summary>
    public abstract class ValueType
    {
    }

    public abstract class Enum : ValueType
    {
    }

    public struct Void
    {
    }

    public struct IntPtr
    {
    }

    public struct UIntPtr
    {
    }

    /// <summary>
    /// A nullable value type, "T?": a value and a flag that says whether there is one. It is a
    /// plain struct, kept where it is declared like any other struct, and nothing is allocated
    /// for it. The compiler reads the two fields itself for "x == null", "x.HasValue", "x.Value",
    /// "x ?? y", "x?.M()" and the lifted operators, so they must be the first two fields, in this
    /// order. Like every value type it is not an object and has no Equals(object).
    /// </summary>
    public struct Nullable<T> where T : struct
    {
        private readonly bool hasValue;
        private readonly T value;

        public Nullable(T value)
        {
            hasValue = true;
            this.value = value;
        }

        public bool HasValue { get { return hasValue; } }

        public T Value { get { return value; } }

        public T GetValueOrDefault() { return value; }

        public T GetValueOrDefault(T defaultValue) { return hasValue ? value : defaultValue; }

        public override int GetHashCode() { return hasValue ? value.GetHashCode() : 0; }

        public override string ToString() { return hasValue ? value.ToString() : ""; }

#if CS2X_NULL_CHECKS
        /// <summary>
        /// What "x.Value" and "(T)x" read in a build with --null-checks: no value is an
        /// InvalidOperationException, as in .NET. Without the option the method does not exist
        /// and the value field is read.
        /// </summary>
        internal T CheckedValue()
        {
            if (!hasValue) throw new InvalidOperationException("Nullable object must have a value.");
            return value;
        }
#endif
    }

    public abstract class Type
    {
    }

    public struct RuntimeTypeHandle
    {
    }

    public struct RuntimeFieldHandle
    {
    }

    public interface IDisposable
    {
        void Dispose();
    }

    public interface IEquatable<T>
    {
        bool Equals(T other);
    }

    public interface IComparable<T>
    {
        int CompareTo(T other);
    }
}

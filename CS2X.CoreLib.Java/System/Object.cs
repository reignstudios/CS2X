namespace System
{
    [CS2X.Native("java.lang.Object")]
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

        [CS2X.Native("!cs2x.runtime.Types.name")]
        private static extern string GetTypeName(object value);

        [CS2X.Native("java.lang.System.identityHashCode($0)")]
        private static extern int GetAddressHashCode(object value);
    }

    /// <summary>
    /// Base of structs and enums; a variable of this type is a java.lang.Object. Its methods run on boxed values: the defaults compare and hash the
    /// bytes of the value, which is exact for enums; structs that are compared should override them.
    /// </summary>
    [CS2X.Native("java.lang.Object")]
    public abstract class ValueType
    {
        [CS2X.Native("cs2x.runtime.Types.valueEquals")]
        public override extern bool Equals(object obj);

        [CS2X.Native("cs2x.runtime.Types.valueHash")]
        public override extern int GetHashCode();
    }

    [CS2X.Native("java.lang.Object")]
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
    /// A nullable value type, "T?". CS2X compiles it as a boxing type: the value in a box, or null
    /// for no value. The compiler writes every use of these members itself (a test for null, an
    /// unboxing), so they are declared here for C# to know them and none of them is compiled.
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

        public override bool Equals(object other) { return hasValue ? value.Equals(other) : other == null; }

        public override int GetHashCode() { return hasValue ? value.GetHashCode() : 0; }

        public override string ToString() { return hasValue ? value.ToString() : ""; }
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

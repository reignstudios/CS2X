package cs2x.runtime;

/**
 * What the class of a C# value type is: a struct, and the box of a primitive or an enum. The
 * runtime copies and compares values through it without knowing their class.
 */
public interface Value extends Typed
{
    /** ValueType.Equals: the other object is a value of the same type with the same fields. */
    boolean $valueEquals(java.lang.Object other);

    /** ValueType.GetHashCode: a hash of the fields; the value itself for an enum. */
    int $valueHash();

    /** A new object with the same value. */
    java.lang.Object $copy();

    /** Makes this object the value of another of the same class. */
    void $assign(java.lang.Object other);
}

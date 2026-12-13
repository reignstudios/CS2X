package cs2x.runtime;

/**
 * What the class of a C# struct is. The runtime copies values through it without knowing
 * their class.
 */
public interface Value extends Typed
{
    /** A new object with the same value. */
    java.lang.Object $copy();

    /** Makes this object the value of another of the same class. */
    void $assign(java.lang.Object other);
}

package cs2x.runtime;

/**
 * A variable that holds a reference and is passed by reference (ref, out): the variable is the
 * field of this object, and the object is what is passed.
 */
public final class RefObject
{
    public java.lang.Object v;

    public RefObject()
    {
    }

    public RefObject(java.lang.Object v)
    {
        this.v = v;
    }
}

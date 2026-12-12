package cs2x.runtime;

/**
 * A variable of type long and ulong that is passed by reference (ref, out): the variable is the field of this
 * object, and the object is what is passed.
 */
public final class RefLong
{
    public long v;

    public RefLong()
    {
    }

    public RefLong(long v)
    {
        this.v = v;
    }
}

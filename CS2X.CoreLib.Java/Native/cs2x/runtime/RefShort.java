package cs2x.runtime;

/**
 * A variable of type short that is passed by reference (ref, out): the variable is the field of this
 * object, and the object is what is passed.
 */
public final class RefShort
{
    public short v;

    public RefShort()
    {
    }

    public RefShort(short v)
    {
        this.v = v;
    }
}

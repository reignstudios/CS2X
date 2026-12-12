package cs2x.runtime;

/**
 * A variable of type byte and sbyte that is passed by reference (ref, out): the variable is the field of this
 * object, and the object is what is passed.
 */
public final class RefByte
{
    public byte v;

    public RefByte()
    {
    }

    public RefByte(byte v)
    {
        this.v = v;
    }
}

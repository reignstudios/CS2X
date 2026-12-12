package cs2x.runtime;

/**
 * A variable of type char and ushort that is passed by reference (ref, out): the variable is the field of this
 * object, and the object is what is passed.
 */
public final class RefChar
{
    public char v;

    public RefChar()
    {
    }

    public RefChar(char v)
    {
        this.v = v;
    }
}

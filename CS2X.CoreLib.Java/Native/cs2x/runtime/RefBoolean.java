package cs2x.runtime;

/**
 * A variable of type bool that is passed by reference (ref, out): the variable is the field of this
 * object, and the object is what is passed.
 */
public final class RefBoolean
{
    public boolean v;

    public RefBoolean()
    {
    }

    public RefBoolean(boolean v)
    {
        this.v = v;
    }
}

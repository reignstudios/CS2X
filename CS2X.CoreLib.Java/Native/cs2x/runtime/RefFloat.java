package cs2x.runtime;

/**
 * A variable of type float that is passed by reference (ref, out): the variable is the field of this
 * object, and the object is what is passed.
 */
public final class RefFloat
{
    public float v;

    public RefFloat()
    {
    }

    public RefFloat(float v)
    {
        this.v = v;
    }
}

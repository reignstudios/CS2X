package cs2x.runtime;

/**
 * A variable of type double that is passed by reference (ref, out): the variable is the field of this
 * object, and the object is what is passed.
 */
public final class RefDouble
{
    public double v;

    public RefDouble()
    {
    }

    public RefDouble(double v)
    {
        this.v = v;
    }
}

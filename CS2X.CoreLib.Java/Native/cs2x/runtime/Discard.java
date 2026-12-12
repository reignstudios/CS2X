package cs2x.runtime;

/**
 * Evaluates an expression for what it does and drops its value. Java only accepts a few kinds
 * of expression as a statement (a call, an assignment, ++ and --); every other kind is passed
 * here. The call compiles to nothing.
 */
public final class Discard
{
    private Discard()
    {
    }

    public static void of(boolean value)
    {
    }

    public static void of(int value)
    {
    }

    public static void of(long value)
    {
    }

    public static void of(float value)
    {
    }

    public static void of(double value)
    {
    }

    public static void of(java.lang.Object value)
    {
    }
}

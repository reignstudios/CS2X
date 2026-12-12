package cs2x.runtime;

/** What the checks of a build with check options share. */
public final class Checks
{
    private Checks()
    {
    }

    /**
     * Called when an argument check of the library fails, before it throws. It does nothing in
     * a program; it is the one place to stop at in a debugger.
     */
    public static void argumentCheckFailed()
    {
    }

    /**
     * a / b with --arithmetic-checks. The smallest int divided by -1 is no error of Java (the
     * result is the dividend); in C# it is OverflowException. A division by zero is Java's own
     * error, which such a build turns into DivideByZeroException.
     */
    public static int divide(int a, int b)
    {
        if (b == -1 && a == java.lang.Integer.MIN_VALUE) Hooks.overflow();
        return a / b;
    }

    public static long divide(long a, long b)
    {
        if (b == -1L && a == java.lang.Long.MIN_VALUE) Hooks.overflow();
        return a / b;
    }

    /** A cast to System.Array with --cast-checks: null, or an array. */
    public static java.lang.Object array(java.lang.Object value)
    {
        if (value != null && !value.getClass().isArray()) Hooks.invalidCast();
        return value;
    }
}
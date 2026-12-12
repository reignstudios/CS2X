package cs2x.runtime;

/**
 * The Java class System.Exception extends, so that a C# exception is thrown and caught with
 * Java's own throw and catch.
 *
 * It records no stack trace: walking the stack is what makes a Java exception expensive, and
 * C# code cannot ask for the trace. A debug build ("cs2x --debug") records it, for a debugger.
 */
public class Thrown extends java.lang.RuntimeException implements Typed
{
    protected Thrown()
    {
        super(null, null, false, Hooks.DEBUG);
    }

    public java.lang.String $name()
    {
        return "System.Exception";
    }
}

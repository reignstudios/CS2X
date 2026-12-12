package cs2x.runtime;

/** What every generated class is: an object that knows the name of its C# type. */
public interface Typed
{
    /** The full name of the C# type, as Object.ToString gives it. */
    java.lang.String $name();
}

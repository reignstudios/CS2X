package cs2x.runtime;

/**
 * What System.Threading.Interlocked and Volatile work through in a program with threads: a
 * VarHandle of Java reaches the variable itself (a field, an array element, the field of a
 * holder of a local that is passed by reference), and the operation on it is one of the
 * processor. The generated code calls the handle; this class only makes the handles.
 */
public final class Atomic
{
    /* The elements of arrays. */
    public static final java.lang.invoke.VarHandle BOOLEANS = java.lang.invoke.MethodHandles.arrayElementVarHandle(boolean[].class);
    public static final java.lang.invoke.VarHandle INTS = java.lang.invoke.MethodHandles.arrayElementVarHandle(int[].class);
    public static final java.lang.invoke.VarHandle LONGS = java.lang.invoke.MethodHandles.arrayElementVarHandle(long[].class);
    public static final java.lang.invoke.VarHandle OBJECTS = java.lang.invoke.MethodHandles.arrayElementVarHandle(java.lang.Object[].class);

    /* The variable in a holder. */
    public static final java.lang.invoke.VarHandle REF_BOOLEAN = field(RefBoolean.class, "v", boolean.class);
    public static final java.lang.invoke.VarHandle REF_INT = field(RefInt.class, "v", int.class);
    public static final java.lang.invoke.VarHandle REF_LONG = field(RefLong.class, "v", long.class);
    public static final java.lang.invoke.VarHandle REF_OBJECT = field(RefObject.class, "v", java.lang.Object.class);

    private Atomic()
    {
    }

    /** The handle of a field of the objects of a class. */
    public static java.lang.invoke.VarHandle field(java.lang.Class<?> owner, java.lang.String name, java.lang.Class<?> type)
    {
        try
        {
            return java.lang.invoke.MethodHandles.lookup().findVarHandle(owner, name, type);
        }
        catch (java.lang.ReflectiveOperationException error)
        {
            throw new java.lang.IllegalStateException(error);
        }
    }

    /** The handle of a static field of a class. */
    public static java.lang.invoke.VarHandle staticField(java.lang.Class<?> owner, java.lang.String name, java.lang.Class<?> type)
    {
        try
        {
            return java.lang.invoke.MethodHandles.lookup().findStaticVarHandle(owner, name, type);
        }
        catch (java.lang.ReflectiveOperationException error)
        {
            throw new java.lang.IllegalStateException(error);
        }
    }
}

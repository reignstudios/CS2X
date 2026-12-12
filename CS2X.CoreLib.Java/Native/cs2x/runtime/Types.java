package cs2x.runtime;

/** What System.Object and System.ValueType ask about an object whose class they do not know. */
public final class Types
{
    private Types()
    {
    }

    /**
     * Object.ToString of an object that does not override it: the name of its C# type. Every
     * generated class says its own. An array has the name of what it is stored as: Java has one
     * int[] for int, uint and every enum over them.
     */
    public static java.lang.String name(java.lang.Object value)
    {
        if (value instanceof Typed typed) return typed.$name();
        if (value instanceof java.lang.String) return "System.String";
        java.lang.Class<?> type = value.getClass();
        if (type.isArray()) return name(type);
        return type.isSynthetic() || type.isHidden() ? "System.Delegate" : "System.Object";
    }

    private static java.lang.String name(java.lang.Class<?> type)
    {
        if (type.isArray()) return name(type.getComponentType()) + "[]";
        if (type == int.class) return "System.Int32";
        if (type == byte.class) return "System.Byte";
        if (type == char.class) return "System.Char";
        if (type == double.class) return "System.Double";
        if (type == float.class) return "System.Single";
        if (type == long.class) return "System.Int64";
        if (type == short.class) return "System.Int16";
        if (type == boolean.class) return "System.Boolean";
        if (type == java.lang.String.class) return "System.String";
        if (type == java.lang.Object.class) return "System.Object";
        try
        {
            /* A generated class has its C# name in a constant. */
            return (java.lang.String)type.getField("$NAME").get(null);
        }
        catch (java.lang.ReflectiveOperationException | java.lang.RuntimeException none)
        {
            return "System.Object";
        }
    }

    /**
     * ToString of an object of any class: what it says itself, and the name of its C# type for
     * an array or a delegate, which have no ToString of C#.
     */
    public static java.lang.String text(java.lang.Object value)
    {
        if (value instanceof Delegate) return name(value);
        if (value instanceof Typed || value instanceof java.lang.String) return value.toString();
        return name(value);
    }

    /** True for an array of any kind: what "is System.Array" asks. */
    public static boolean isArray(java.lang.Object value)
    {
        return value != null && value.getClass().isArray();
    }

    /** GetHashCode of an object of any class. A string has the hash code of C#, not the one of Java. */
    public static int hash(java.lang.Object value)
    {
        return value instanceof java.lang.String text ? Strings.hash(text) : value.hashCode();
    }

    /** ValueType.Equals of a value type that does not override it: the same type and the same value. */
    public static boolean valueEquals(java.lang.Object value, java.lang.Object other)
    {
        return ((Value)value).$valueEquals(other);
    }

    /** ValueType.GetHashCode of a value type that does not override it. */
    public static int valueHash(java.lang.Object value)
    {
        return ((Value)value).$valueHash();
    }
}

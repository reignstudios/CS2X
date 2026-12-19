package cs2x.runtime;

/** System.Array. An array is a Java array. */
public final class Arrays
{
    private Arrays()
    {
    }

    /**
     * Array.Copy. The ranges may overlap. An array of structs holds one object per element,
     * and each element keeps its object: the values are copied, not the references.
     */
    public static void copy(java.lang.Object source, int sourceIndex, java.lang.Object destination, int destinationIndex, int length)
    {
        if (length <= 0) return;
        if (source instanceof Value[] from)
        {
            Value[] to = (Value[])destination;
            if (from == to && sourceIndex < destinationIndex)
            {
                for (int i = length - 1; i >= 0; i--) to[destinationIndex + i].$assign(from[sourceIndex + i]);
            }
            else
            {
                for (int i = 0; i < length; i++) to[destinationIndex + i].$assign(from[sourceIndex + i]);
            }
            return;
        }
        java.lang.System.arraycopy(source, sourceIndex, destination, destinationIndex, length);
    }

    /**
     * Array.Resize: java.util.Arrays.copyOf, which is how Java resizes an array (a Java array
     * has a fixed size, so the result is a new one). Null for an array of structs, which holds
     * one object per element: the caller makes the new array and copies the values.
     */
    public static java.lang.Object copyOf(java.lang.Object array, int length)
    {
        if (array instanceof int[] values) return java.util.Arrays.copyOf(values, length);
        if (array instanceof Value[]) return null;
        if (array instanceof java.lang.Object[] values) return java.util.Arrays.copyOf(values, length);
        if (array instanceof byte[] values) return java.util.Arrays.copyOf(values, length);
        if (array instanceof char[] values) return java.util.Arrays.copyOf(values, length);
        if (array instanceof long[] values) return java.util.Arrays.copyOf(values, length);
        if (array instanceof double[] values) return java.util.Arrays.copyOf(values, length);
        if (array instanceof float[] values) return java.util.Arrays.copyOf(values, length);
        if (array instanceof short[] values) return java.util.Arrays.copyOf(values, length);
        return java.util.Arrays.copyOf((boolean[])array, length);
    }

    /**
     * Array.Clone: the clone() of the Java array, which the virtual machine copies as one
     * block and which keeps the class of the array. An array of structs holds one object per
     * element, so each element of the new array then gets an object of its own with the value.
     */
    public static java.lang.Object clone(java.lang.Object array)
    {
        if (array instanceof int[] values) return values.clone();
        if (array instanceof Value[] values)
        {
            Value[] result = values.clone();
            for (int i = 0; i < result.length; i++) result[i] = (Value)result[i].$copy();
            return result;
        }
        if (array instanceof java.lang.Object[] values) return values.clone();
        if (array instanceof byte[] values) return values.clone();
        if (array instanceof char[] values) return values.clone();
        if (array instanceof long[] values) return values.clone();
        if (array instanceof double[] values) return values.clone();
        if (array instanceof float[] values) return values.clone();
        if (array instanceof short[] values) return values.clone();
        return ((boolean[])array).clone();
    }

    /** Array.Copy with --argument-checks. */
    public static void copyChecked(java.lang.Object source, int sourceIndex, java.lang.Object destination, int destinationIndex, int length)
    {
        if (source == null || destination == null)
        {
            Checks.argumentCheckFailed();
            Hooks.nullReference();
        }
        /* Arrays of different element types are different Java classes; arrays of classes are all arrays of references. */
        java.lang.Class<?> from = source.getClass().getComponentType();
        java.lang.Class<?> to = destination.getClass().getComponentType();
        if (from != to && (from.isPrimitive() || to.isPrimitive() || Value.class.isAssignableFrom(from) || Value.class.isAssignableFrom(to)))
        {
            Checks.argumentCheckFailed();
            Hooks.invalidCast();
        }
        if (length < 0 || sourceIndex < 0 || destinationIndex < 0
            || sourceIndex > java.lang.reflect.Array.getLength(source) - length
            || destinationIndex > java.lang.reflect.Array.getLength(destination) - length)
        {
            Checks.argumentCheckFailed();
            Hooks.indexOutOfRange();
        }
        copy(source, sourceIndex, destination, destinationIndex, length);
    }
}

package cs2x.runtime;

/** What System.String needs beyond the methods of java.lang.String. */
public final class Strings
{
    private Strings()
    {
    }

    /** a == b of C#: by text, and either side may be null. */
    public static boolean equal(java.lang.String a, java.lang.String b)
    {
        return a == b || (a != null && a.equals(b));
    }

    /** A string as an operand of +: null counts as "" (Java would write "null"). */
    public static java.lang.String text(java.lang.String value)
    {
        return value == null ? "" : value;
    }

    /**
     * text[index] without --bounds-checks. The index Length reads 0, as on the C target, where it is
     * the terminator; any other index out of range is Java's own error.
     */
    public static char charAt(java.lang.String text, int index)
    {
        return index == text.length() ? (char)0 : text.charAt(index);
    }

    /** String.GetHashCode: the formula of the C runtime, so a string has the same hash code on every target. */
    public static int hash(java.lang.String text)
    {
        int hash = 5381;
        for (int i = 0, length = text.length(); i < length; i++) hash = (hash * 33) ^ text.charAt(i);
        return hash;
    }

    public static java.lang.String substring(java.lang.String text, int start, int length)
    {
        return text.substring(start, start + length);
    }

    /** new string(c, count). */
    public static java.lang.String fromChar(char value, int count)
    {
        return count == 1 ? java.lang.String.valueOf(value) : count <= 0 ? "" : java.lang.String.valueOf(value).repeat(count);
    }

    /* ---- With --bounds-checks or --argument-checks ------------------------------------------- */

    /** text[index] with --bounds-checks. */
    public static char charAtChecked(java.lang.String text, int index)
    {
        if (index < 0 || index >= text.length()) Hooks.indexOutOfRange();
        return text.charAt(index);
    }

    public static java.lang.String substringChecked(java.lang.String text, int start, int length)
    {
        if (start < 0 || length < 0 || start > text.length() - length)
        {
            Checks.argumentCheckFailed();
            Hooks.indexOutOfRange();
        }
        return text.substring(start, start + length);
    }

    public static java.lang.String fromCharsChecked(char[] chars, int start, int length)
    {
        if (chars == null)
        {
            Checks.argumentCheckFailed();
            Hooks.nullReference();
        }
        if (start < 0 || length < 0 || start > chars.length - length)
        {
            Checks.argumentCheckFailed();
            Hooks.indexOutOfRange();
        }
        return new java.lang.String(chars, start, length);
    }

    public static java.lang.String fromCharChecked(char value, int count)
    {
        if (count < 0)
        {
            Checks.argumentCheckFailed();
            Hooks.indexOutOfRange();
        }
        return fromChar(value, count);
    }
}

package cs2x.runtime;

/** Numbers: text of floating point values, ulong and floating point, pow, the seed of Random. */
public final class Numbers
{
    private Numbers()
    {
    }

    /**
     * Formats a floating point value the way .NET does by default, with the rules of the C
     * runtime (cs2x_real_to_string in cs2x_runtime.c): the shortest digit string that
     * round-trips, in scientific notation when the exponent is large or very small.
     *
     * The digits are the ones of Double.toString and Float.toString, which are the shortest
     * that give the value back (Java 19 and later).
     */
    private static java.lang.String realToString(java.lang.String text, int limit)
    {
        boolean negative = text.charAt(0) == '-';
        int start = negative ? 1 : 0;
        int mark = text.indexOf('E');
        int exponent = mark < 0 ? 0 : java.lang.Integer.parseInt(text.substring(mark + 1));
        int end = mark < 0 ? text.length() : mark;
        int point = text.indexOf('.');

        java.lang.StringBuilder all = new java.lang.StringBuilder(24);
        all.append(text, start, point).append(text, point + 1, end);
        exponent += point - start - 1;

        /* 0.001 is the digits 0001: the zeros in front move the exponent. */
        int first = 0;
        while (first < all.length() - 1 && all.charAt(first) == '0')
        {
            first++;
            exponent--;
        }
        int count = all.length();
        while (count > first + 1 && all.charAt(count - 1) == '0') count--;
        java.lang.String digits = all.substring(first, count);
        count = digits.length();

        int scale = exponent + 1;
        java.lang.StringBuilder result = new java.lang.StringBuilder(32);
        if (negative) result.append('-');
        if (scale > (count > limit ? count : limit) || scale < -3)
        {
            int magnitude = exponent < 0 ? -exponent : exponent;
            result.append(digits.charAt(0));
            if (count > 1) result.append('.').append(digits, 1, count);
            result.append('E').append(exponent < 0 ? '-' : '+');
            if (magnitude < 10) result.append('0');
            return result.append(magnitude).toString();
        }
        if (scale <= 0)
        {
            result.append("0.");
            for (int i = 0; i < -scale; i++) result.append('0');
            return result.append(digits).toString();
        }
        if (count > scale) return result.append(digits, 0, scale).append('.').append(digits, scale, count).toString();
        result.append(digits);
        for (int i = count; i < scale; i++) result.append('0');
        return result.toString();
    }

    public static java.lang.String doubleToString(double value)
    {
        if (value != value) return "NaN";
        if (value == java.lang.Double.POSITIVE_INFINITY) return "\u221E";
        if (value == java.lang.Double.NEGATIVE_INFINITY) return "-\u221E";
        if (value == 0) return 1 / value < 0 ? "-0" : "0";
        return realToString(java.lang.Double.toString(value), 15);
    }

    public static java.lang.String singleToString(float value)
    {
        if (value != value) return "NaN";
        if (value == java.lang.Float.POSITIVE_INFINITY) return "\u221E";
        if (value == java.lang.Float.NEGATIVE_INFINITY) return "-\u221E";
        if (value == 0) return 1 / value < 0 ? "-0" : "0";
        return realToString(java.lang.Float.toString(value), 7);
    }

    /** (double)ulong: a long of Java is signed, so the upper half of the range goes through half the value. */
    public static double uint64ToDouble(long value)
    {
        if (value >= 0) return (double)value;
        return (double)((value >>> 1) | (value & 1)) * 2.0;
    }

    public static float uint64ToSingle(long value)
    {
        if (value >= 0) return (float)value;
        return (float)((value >>> 1) | (value & 1)) * 2.0f;
    }

    /** (ulong)double. */
    public static long doubleToUInt64(double value)
    {
        if (value < 9223372036854775808.0) return (long)value;
        return (long)(value - 9223372036854775808.0) ^ java.lang.Long.MIN_VALUE;
    }

    /** pow of C: Java says NaN in these cases. */
    public static double pow(double value, double power)
    {
        if (value == 1 || power == 0) return 1;
        if (value == -1 && (power == java.lang.Double.POSITIVE_INFINITY || power == java.lang.Double.NEGATIVE_INFINITY)) return 1;
        return java.lang.StrictMath.pow(value, power);
    }

    /** The seed of "new Random()": different in every run. */
    public static int randomSeed()
    {
        long time = java.lang.System.nanoTime() ^ java.lang.System.currentTimeMillis();
        return (int)(time ^ (time >>> 32));
    }
}

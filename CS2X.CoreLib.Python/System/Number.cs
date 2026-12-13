namespace System
{
    /// <summary>
    /// Number formatting and parsing shared by the primitive types. Python formats an integer
    /// the way C# does, so that is used (cs2x_text is str on Python 3 and unicode on Python 2.7).
    /// Floating point text follows .NET, not Python: a function of the runtime takes the
    /// shortest digits Python finds and writes them the way the C runtime does. A float is a
    /// double inside on this target, and its text is the one of the value rounded to single
    /// precision.
    /// </summary>
    internal static class Number
    {
        [CS2X.Native("!cs2x_text($0)")]
        private static extern string UInt32Text(uint value);

        [CS2X.Native("!cs2x_text($0)")]
        private static extern string UInt64Text(ulong value);

        public static string UInt32ToString(uint value, bool negative)
        {
            return negative ? "-" + UInt32Text(value) : UInt32Text(value);
        }

        [CS2X.Native("!cs2x_text($0)")]
        public static extern string Int32ToString(int value);

        public static string UInt64ToString(ulong value, bool negative)
        {
            return negative ? "-" + UInt64Text(value) : UInt64Text(value);
        }

        [CS2X.Native("!cs2x_text($0)")]
        public static extern string Int64ToString(long value);

        [CS2X.Native("!cs2x_double_to_string")]
        public static extern string DoubleToString(double value);

        [CS2X.Native("!cs2x_single_to_string")]
        public static extern string SingleToString(float value);

        public static long ParseInt64(string s)
        {
#if CS2X_ARGUMENT_CHECKS
            if (s == null) CS2X.ArgumentChecks.ThrowNull("s");
#endif

            int index = 0;
            int end = s.Length;
            while (index < end && Char.IsWhiteSpace(s[index])) index++;
            while (end > index && Char.IsWhiteSpace(s[end - 1])) end--;

            bool negative = false;
            if (index < end && (s[index] == '-' || s[index] == '+'))
            {
                negative = s[index] == '-';
                index++;
            }

            if (index >= end) throw new FormatException("The input string was not in a correct format.");

            long result = 0;
            while (index < end)
            {
                char c = s[index];
                if (c < '0' || c > '9') throw new FormatException("The input string was not in a correct format.");
                result = result * 10 + (c - '0');
                index++;
            }
            return negative ? -result : result;
        }
    }
}
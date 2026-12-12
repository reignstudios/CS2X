namespace System
{
    /// <summary>
    /// Number formatting and parsing shared by the primitive types. Java formats an integer the
    /// way C# does, signed or unsigned, so its methods are used. Floating point text follows
    /// .NET, not Java: a method of the runtime takes the shortest digits Java finds and writes
    /// them the way the C runtime does.
    /// </summary>
    internal static class Number
    {
        [CS2X.Native("!java.lang.Integer.toUnsignedString($0)")]
        private static extern string UInt32Text(uint value);

        [CS2X.Native("!java.lang.Long.toUnsignedString($0)")]
        private static extern string UInt64Text(ulong value);

        public static string UInt32ToString(uint value, bool negative)
        {
            return negative ? "-" + UInt32Text(value) : UInt32Text(value);
        }

        [CS2X.Native("!java.lang.Integer.toString($0)")]
        public static extern string Int32ToString(int value);

        public static string UInt64ToString(ulong value, bool negative)
        {
            return negative ? "-" + UInt64Text(value) : UInt64Text(value);
        }

        [CS2X.Native("!java.lang.Long.toString($0)")]
        public static extern string Int64ToString(long value);

        [CS2X.Native("!cs2x.runtime.Numbers.doubleToString")]
        public static extern string DoubleToString(double value);

        [CS2X.Native("!cs2x.runtime.Numbers.singleToString")]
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
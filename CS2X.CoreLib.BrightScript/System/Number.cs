namespace System
{
    /// <summary>
    /// Number formatting and parsing shared by the primitive types. The text of a number is the
    /// one BrightScript gives it (ToStr()), for every kind of number. For an integer that is
    /// the text of C#. For a float and a double it is not: BrightScript writes six significant
    /// digits, and an exponent as "e+08" (AGENTS.md, "BrightScript target"). A uint is a
    /// LongInteger on this target and a ulong is one too, which is signed: a ulong from 2^63
    /// up has the text of a negative number.
    /// </summary>
    internal static class Number
    {
        [CS2X.Native("!$0.ToStr()")]
        private static extern string UInt32Text(uint value);

        [CS2X.Native("!$0.ToStr()")]
        private static extern string UInt64Text(ulong value);

        public static string UInt32ToString(uint value, bool negative)
        {
            return negative ? "-" + UInt32Text(value) : UInt32Text(value);
        }

        [CS2X.Native("!$0.ToStr()")]
        public static extern string Int32ToString(int value);

        public static string UInt64ToString(ulong value, bool negative)
        {
            return negative ? "-" + UInt64Text(value) : UInt64Text(value);
        }

        [CS2X.Native("!$0.ToStr()")]
        public static extern string Int64ToString(long value);

        [CS2X.Native("!$0.ToStr()")]
        public static extern string DoubleToString(double value);

        [CS2X.Native("!$0.ToStr()")]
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
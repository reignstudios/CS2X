namespace System
{
    /// <summary>Number formatting and parsing shared by the primitive types.</summary>
    internal static class Number
    {
        [CS2X.ReturnsNew]
        public static string UInt32ToString(uint value, bool negative)
        {
            char[] buffer = new char[11];
            int position = buffer.Length;
            do
            {
                position--;
                buffer[position] = (char)('0' + (int)(value % 10));
                value /= 10;
            }
            while (value != 0);

            if (negative)
            {
                position--;
                buffer[position] = '-';
            }
            string text = new string(buffer, position, buffer.Length - position);
            GC.Free(buffer);
            return text;
        }

        [CS2X.ReturnsNew]
        public static string Int32ToString(int value)
        {
            if (value < 0) return UInt32ToString((uint)(-(value + 1)) + 1, true);
            return UInt32ToString((uint)value, false);
        }

        [CS2X.ReturnsNew]
        public static string UInt64ToString(ulong value, bool negative)
        {
            char[] buffer = new char[21];
            int position = buffer.Length;
            do
            {
                position--;
                buffer[position] = (char)('0' + (int)(value % 10));
                value /= 10;
            }
            while (value != 0);

            if (negative)
            {
                position--;
                buffer[position] = '-';
            }
            string text = new string(buffer, position, buffer.Length - position);
            GC.Free(buffer);
            return text;
        }

        [CS2X.ReturnsNew]
        public static string Int64ToString(long value)
        {
            if (value < 0) return UInt64ToString((ulong)(-(value + 1)) + 1, true);
            return UInt64ToString((ulong)value, false);
        }

        [CS2X.ReturnsNew]
        [CS2X.Native("cs2x_double_to_string")]
        public static extern string DoubleToString(double value);

        [CS2X.ReturnsNew]
        [CS2X.Native("cs2x_single_to_string")]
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

            // Unsigned, so that the digits of the smallest number (and of one that is too long)
            // wrap around: a signed sum that leaves its range is undefined behaviour in C.
            ulong result = 0;
            while (index < end)
            {
                char c = s[index];
                if (c < '0' || c > '9') throw new FormatException("The input string was not in a correct format.");
                result = result * 10 + (ulong)(c - '0');
                index++;
            }
            return negative ? (long)(0 - result) : (long)result;
        }
    }
}

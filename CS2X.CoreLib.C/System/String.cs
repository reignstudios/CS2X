namespace System
{
    /// <summary>Immutable UTF-16 text. The layout is owned by the native runtime (cs2x_string).</summary>
    [CS2X.Native("cs2x_string")]
    public sealed class String : IComparable<string>, IEquatable<string>, System.Collections.IEnumerable
    {
        // The C# compiler only accepts foreach over a string when String is IEnumerable. CS2X lowers
        // that loop to an index loop, so this method is never called.
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return null;
        }

        public static readonly string Empty = "";

        [CS2X.Native("length")]
        public int Length { get; }

        [CS2X.Native("cs2x_string_from_chars")]
        public extern String(char[] value, int startIndex, int length);

        [CS2X.Native("cs2x_string_from_char")]
        public extern String(char c, int count);

        // The C# compiler looks this indexer up by its .NET name, "Chars", when it compiles foreach over a string.
        [System.Runtime.CompilerServices.IndexerName("Chars")]
        public extern char this[int index]
        {
            [CS2X.Native("cs2x_string_get_char")]
            get;
        }

        [CS2X.Native("cs2x_string_concat")]
        public static extern string Concat(string str0, string str1);

        public static string Concat(string str0, string str1, string str2)
        {
            return Concat(Concat(str0, str1), str2);
        }

        public static string Concat(string str0, string str1, string str2, string str3)
        {
            return Concat(Concat(str0, str1), Concat(str2, str3));
        }

        public static string Concat(params string[] values)
        {
            string result = "";
            for (int i = 0; i < values.Length; i++) result = Concat(result, values[i]);
            return result;
        }

        public static string Format(string format, object arg0)
        {
            return Format(format, new object[] { arg0 });
        }

        public static string Format(string format, object arg0, object arg1)
        {
            return Format(format, new object[] { arg0, arg1 });
        }

        public static string Format(string format, object arg0, object arg1, object arg2)
        {
            return Format(format, new object[] { arg0, arg1, arg2 });
        }

        /// <summary>
        /// Replaces {0}, {1}, ... with the text of the matching argument; {{ and }} stand for braces.
        /// Alignment and format specifiers ({0,5}, {0:x}) are not supported.
        /// </summary>
        public static string Format(string format, params object[] args)
        {
#if CS2X_ARGUMENT_CHECKS
            if (format == null) CS2X.ArgumentChecks.ThrowNull("format");
            if (args == null) CS2X.ArgumentChecks.ThrowNull("args");
#endif

            string result = "";
            int start = 0;
            int i = 0;
            while (i < format.Length)
            {
                char c = format[i];
                if (c != '{' && c != '}')
                {
                    i++;
                    continue;
                }

                if (i + 1 < format.Length && format[i + 1] == c)
                {
                    result = Concat(result, format.Substring(start, i - start + 1));
                    i += 2;
                    start = i;
                    continue;
                }
                if (c == '}') throw new FormatException("Input string was not in a correct format.");

                result = Concat(result, format.Substring(start, i - start));
                i++;
                int index = 0;
                int digits = 0;
                while (i < format.Length && Char.IsDigit(format[i]))
                {
                    index = index * 10 + (format[i] - '0');
                    digits++;
                    i++;
                }
                if (digits == 0 || i >= format.Length || format[i] != '}') throw new FormatException("Input string was not in a correct format.");
                if (index >= args.Length) throw new FormatException("Index (zero based) must be greater than or equal to zero and less than the size of the argument list.");

                object argument = args[index];
                if (argument != null) result = Concat(result, argument.ToString());
                i++;
                start = i;
            }
            return Concat(result, format.Substring(start, i - start));
        }

        [CS2X.Native("cs2x_string_equals")]
        public static extern bool Equals(string a, string b);

        public static bool operator ==(string a, string b)
        {
            return Equals(a, b);
        }

        public static bool operator !=(string a, string b)
        {
            return !Equals(a, b);
        }

        public bool Equals(string value)
        {
            return Equals(this, value);
        }

        public override bool Equals(object obj)
        {
            return Equals(this, obj as string);
        }

        [CS2X.Native("cs2x_string_get_hash_code")]
        public override extern int GetHashCode();

        public override string ToString()
        {
            return this;
        }

        [CS2X.Native("cs2x_string_substring")]
        public extern string Substring(int startIndex, int length);

        public string Substring(int startIndex)
        {
            return Substring(startIndex, Length - startIndex);
        }

        public static bool IsNullOrEmpty(string value)
        {
            return value == null || value.Length == 0;
        }

        public int IndexOf(char value)
        {
            for (int i = 0; i < Length; i++)
            {
                if (this[i] == value) return i;
            }
            return -1;
        }

        public int IndexOf(string value)
        {
            int last = Length - value.Length;
            for (int start = 0; start <= last; start++)
            {
                int matched = 0;
                while (matched < value.Length && this[start + matched] == value[matched]) matched++;
                if (matched == value.Length) return start;
            }
            return -1;
        }

        public bool Contains(string value)
        {
            return IndexOf(value) >= 0;
        }

        public bool StartsWith(string value)
        {
            if (value.Length > Length) return false;
            for (int i = 0; i < value.Length; i++)
            {
                if (this[i] != value[i]) return false;
            }
            return true;
        }

        public bool EndsWith(string value)
        {
            int offset = Length - value.Length;
            if (offset < 0) return false;
            for (int i = 0; i < value.Length; i++)
            {
                if (this[offset + i] != value[i]) return false;
            }
            return true;
        }

        public int CompareTo(string other)
        {
            return CompareOrdinal(this, other);
        }

        public static int CompareOrdinal(string strA, string strB)
        {
            if (ReferenceEquals(strA, strB)) return 0;
            if (strA == null) return -1;
            if (strB == null) return 1;

            int length = strA.Length < strB.Length ? strA.Length : strB.Length;
            for (int i = 0; i < length; i++)
            {
                int difference = strA[i] - strB[i];
                if (difference != 0) return difference;
            }
            return strA.Length - strB.Length;
        }

        public string ToUpper()
        {
            char[] buffer = new char[Length];
            for (int i = 0; i < buffer.Length; i++) buffer[i] = Char.ToUpper(this[i]);
            return new string(buffer, 0, buffer.Length);
        }

        public string ToLower()
        {
            char[] buffer = new char[Length];
            for (int i = 0; i < buffer.Length; i++) buffer[i] = Char.ToLower(this[i]);
            return new string(buffer, 0, buffer.Length);
        }

        public string Trim()
        {
            int start = 0;
            int end = Length;
            while (start < end && Char.IsWhiteSpace(this[start])) start++;
            while (end > start && Char.IsWhiteSpace(this[end - 1])) end--;
            return Substring(start, end - start);
        }

        public char[] ToCharArray()
        {
            char[] result = new char[Length];
            for (int i = 0; i < result.Length; i++) result[i] = this[i];
            return result;
        }
    }
}

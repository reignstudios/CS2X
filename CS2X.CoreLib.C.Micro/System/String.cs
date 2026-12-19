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

        // Every method here that makes a string is marked [CS2X.ReturnsNew]: the string is new,
        // also where its text is that of an argument, and the caller frees it with GC.Free. A
        // string literal is part of the program and is never freed.

        [CS2X.ReturnsNew]
        [CS2X.Native("cs2x_string_concat")]
        public static extern string Concat(string str0, string str1);

        // C# compiles an interpolated string with a hole that is no string only when this method
        // exists. CS2X joins the parts of an interpolated string itself and never calls it, and a
        // program that calls it is refused: the method has nothing behind it.
        [CS2X.ReturnsNew]
        public static extern string Format(string format, params object[] args);

        // The join of all the strings, in a new string. C# also needs this method to exist where
        // more than four strings are joined with "+", which CS2X joins two at a time itself.
        [CS2X.ReturnsNew]
        public static string Concat(params string[] values)
        {
            string result = Copy("");
            for (int i = 0; i < values.Length; i++)
            {
                string longer = Concat(result, values[i]);
                GC.Free(result);
                result = longer;
            }
            return result;
        }

        [CS2X.ReturnsNew]
        public static string Concat(string str0, string str1, string str2)
        {
            string start = Concat(str0, str1);
            string result = Concat(start, str2);
            GC.Free(start);
            return result;
        }

        [CS2X.ReturnsNew]
        public static string Concat(string str0, string str1, string str2, string str3)
        {
            string start = Concat(str0, str1);
            string end = Concat(str2, str3);
            string result = Concat(start, end);
            GC.Free(start);
            GC.Free(end);
            return result;
        }

        /// <summary>A new string with the text of another one. Null gives the empty string.</summary>
        [CS2X.ReturnsNew]
        public static string Copy(string str)
        {
            return Concat(str, null);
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

        // A copy, not this string: what ToString() returns is the caller's to free.
        public override string ToString()
        {
            return Copy(this);
        }

        [CS2X.ReturnsNew]
        [CS2X.Native("cs2x_string_substring")]
        public extern string Substring(int startIndex, int length);

        [CS2X.ReturnsNew]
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

        [CS2X.ReturnsNew]
        public string ToUpper()
        {
            char[] buffer = new char[Length];
            for (int i = 0; i < buffer.Length; i++) buffer[i] = Char.ToUpper(this[i]);
            string result = new string(buffer, 0, buffer.Length);
            GC.Free(buffer);
            return result;
        }

        [CS2X.ReturnsNew]
        public string ToLower()
        {
            char[] buffer = new char[Length];
            for (int i = 0; i < buffer.Length; i++) buffer[i] = Char.ToLower(this[i]);
            string result = new string(buffer, 0, buffer.Length);
            GC.Free(buffer);
            return result;
        }

        [CS2X.ReturnsNew]
        public string Trim()
        {
            int start = 0;
            int end = Length;
            while (start < end && Char.IsWhiteSpace(this[start])) start++;
            while (end > start && Char.IsWhiteSpace(this[end - 1])) end--;
            return Substring(start, end - start);
        }

        [CS2X.ReturnsNew]
        public char[] ToCharArray()
        {
            char[] result = new char[Length];
            for (int i = 0; i < result.Length; i++) result[i] = this[i];
            return result;
        }
    }
}

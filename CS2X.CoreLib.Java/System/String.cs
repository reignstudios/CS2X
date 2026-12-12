namespace System
{
    /// <summary>
    /// Immutable UTF-16 text. On the Java target a string is java.lang.String itself: no object
    /// of CS2X is around it.
    ///
    /// The text of [CS2X.Native] on an extern member says what a call of it becomes:
    ///
    ///   a qualified name   a static method of the Java runtime (Native/cs2x/runtime), called with
    ///                      the receiver first
    ///   text with $0, $1   Java written at the call in place of it, with the receiver and the
    ///                      arguments in those places ($0 is the receiver of an instance member).
    ///                      $s0 is such a place for a string where null counts as "".
    ///                      A "!" in front says that the result is never null.
    ///
    /// Each place is written once and in order, so C#'s evaluation order holds. All knowledge of
    /// the Java string API is here: the emitter knows no member of this class by name.
    ///
    /// Without --bounds-checks the character at index Length is 0, as on the C target, where it
    /// is the terminator; Java would refuse the index, so the runtime tests for it. Every other
    /// index out of range is Java's own error (StringIndexOutOfBoundsException).
    ///
    /// GetHashCode is the formula of the C runtime, so a string has the same hash code on every
    /// target. It is not hashCode() of java.lang.String.
    ///
    /// Members with a C# body are the ones of CS2X.CoreLib.C, unchanged, because the Java
    /// method of the same name gives other results (trim, toUpperCase and toLowerCase know all
    /// of Unicode; CoreLib changes case for ASCII only and has its own list of white space).
    /// </summary>
    [CS2X.Native("java.lang.String")]
    public sealed class String : IComparable<string>, IEquatable<string>, System.Collections.IEnumerable
    {
        // The C# compiler only accepts foreach over a string when String is IEnumerable. CS2X lowers
        // that loop to an index loop, so this method is never called.
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return null;
        }

        public static readonly string Empty = "";

        [CS2X.Native("$0.length()")]
        public int Length { get; }

#if CS2X_ARGUMENT_CHECKS
        [CS2X.Native("!cs2x.runtime.Strings.fromCharsChecked")]
        public extern String(char[] value, int startIndex, int length);

        [CS2X.Native("!cs2x.runtime.Strings.fromCharChecked")]
        public extern String(char c, int count);
#else
        [CS2X.Native("!new java.lang.String($0, $1, $2)")]
        public extern String(char[] value, int startIndex, int length);

        [CS2X.Native("!cs2x.runtime.Strings.fromChar")]
        public extern String(char c, int count);
#endif

        // The C# compiler looks this indexer up by its .NET name, "Chars", when it compiles foreach over a string.
        [System.Runtime.CompilerServices.IndexerName("Chars")]
        public extern char this[int index]
        {
#if CS2X_BOUNDS_CHECKS
            [CS2X.Native("cs2x.runtime.Strings.charAtChecked")]
#else
            // The character at index Length is 0, as on the C target; see the remark on this class.
            [CS2X.Native("cs2x.runtime.Strings.charAt")]
#endif
            get;
        }

        [CS2X.Native("!($s0 + $s1)")]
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

        // A C# string is compared by its text; either side may be null.
        [CS2X.Native("cs2x.runtime.Strings.equal")]
        public static extern bool Equals(string a, string b);

        [CS2X.Native("cs2x.runtime.Strings.equal")]
        public static extern bool operator ==(string a, string b);

        [CS2X.Native("(!cs2x.runtime.Strings.equal($0, $1))")]
        public static extern bool operator !=(string a, string b);

        public bool Equals(string value)
        {
            return Equals(this, value);
        }

        public override bool Equals(object obj)
        {
            return Equals(this, obj as string);
        }

        // The formula of the C runtime, so a string has the same hash code on every target.
        [CS2X.Native("cs2x.runtime.Strings.hash")]
        public override extern int GetHashCode();

        public override string ToString()
        {
            return this;
        }

#if CS2X_ARGUMENT_CHECKS
        [CS2X.Native("!cs2x.runtime.Strings.substringChecked")]
        public extern string Substring(int startIndex, int length);

        public string Substring(int startIndex)
        {
            return Substring(startIndex, Length - startIndex);
        }
#else
        [CS2X.Native("!cs2x.runtime.Strings.substring")]
        public extern string Substring(int startIndex, int length);

        [CS2X.Native("!$0.substring($1)")]
        public extern string Substring(int startIndex);
#endif

        public static bool IsNullOrEmpty(string value)
        {
            return value == null || value.Length == 0;
        }

        // The searches of java.lang.String are ordinal, as the ones of CS2X.CoreLib.C are.
        [CS2X.Native("$0.indexOf($1)")]
        public extern int IndexOf(char value);

        [CS2X.Native("$0.indexOf($1)")]
        public extern int IndexOf(string value);

        [CS2X.Native("$0.contains($1)")]
        public extern bool Contains(string value);

        [CS2X.Native("$0.startsWith($1)")]
        public extern bool StartsWith(string value);

        [CS2X.Native("$0.endsWith($1)")]
        public extern bool EndsWith(string value);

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

        [CS2X.Native("$0.toCharArray()")]
        public extern char[] ToCharArray();
    }
}
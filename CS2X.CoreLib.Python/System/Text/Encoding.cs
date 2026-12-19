namespace System.Text
{
    /// <summary>
    /// Characters as bytes and bytes as characters. Of the encodings of .NET only ASCII is
    /// here. A null argument and a range outside a string or an array are checked only with
    /// --argument-checks.
    /// </summary>
    public abstract class Encoding
    {
        /// <summary>The one ASCII encoding of a program, made when the program starts.</summary>
        public static Encoding ASCII { get; } = new ASCIIEncoding();

        /// <summary>How many bytes the characters of the string are.</summary>
        public abstract int GetByteCount(string s);

        /// <summary>Writes the bytes of charCount characters of the string from charIndex into the array at byteIndex. Returns how many bytes that is.</summary>
        public abstract int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex);

        /// <summary>How many characters count bytes of the array from index are.</summary>
        public abstract int GetCharCount(byte[] bytes, int index, int count);

        /// <summary>The string that count bytes of the array from index are.</summary>
        public abstract string GetString(byte[] bytes, int index, int count);

        public byte[] GetBytes(string s)
        {
#if CS2X_ARGUMENT_CHECKS
            if (s == null) CS2X.ArgumentChecks.ThrowNull("s");
#endif
            byte[] bytes = new byte[GetByteCount(s)];
            GetBytes(s, 0, s.Length, bytes, 0);
            return bytes;
        }

        public string GetString(byte[] bytes)
        {
#if CS2X_ARGUMENT_CHECKS
            if (bytes == null) CS2X.ArgumentChecks.ThrowNull("bytes");
#endif
            return GetString(bytes, 0, bytes.Length);
        }

#if CS2X_ARGUMENT_CHECKS
        internal static void CheckRange(int length, int index, int count, string indexName, string countName)
        {
            if (index < 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException(indexName);
            }
            if (count < 0 || count > length - index)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException(countName);
            }
        }
#endif
    }

    /// <summary>
    /// ASCII: a character up to U+007F is the byte of its number, and a byte up to 0x7F the
    /// character of its number. A character or a byte above that is not ASCII and becomes a
    /// question mark, as in .NET.
    /// </summary>
    public class ASCIIEncoding : Encoding
    {
        public override int GetByteCount(string s)
        {
#if CS2X_ARGUMENT_CHECKS
            if (s == null) CS2X.ArgumentChecks.ThrowNull("s");
#endif
            return s.Length;
        }

        public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
        {
#if CS2X_ARGUMENT_CHECKS
            if (s == null) CS2X.ArgumentChecks.ThrowNull("s");
            if (bytes == null) CS2X.ArgumentChecks.ThrowNull("bytes");
            CheckRange(s.Length, charIndex, charCount, "charIndex", "charCount");
            if (byteIndex < 0 || byteIndex > bytes.Length)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("byteIndex");
            }
            if (charCount > bytes.Length - byteIndex)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentException("The output byte buffer is too small to contain the encoded data. (Parameter 'bytes')");
            }
#endif
            for (int i = 0; i < charCount; i++)
            {
                char c = s[charIndex + i];
                bytes[byteIndex + i] = c < 0x80 ? (byte)c : (byte)'?';
            }
            return charCount;
        }

        public override int GetCharCount(byte[] bytes, int index, int count)
        {
#if CS2X_ARGUMENT_CHECKS
            if (bytes == null) CS2X.ArgumentChecks.ThrowNull("bytes");
            CheckRange(bytes.Length, index, count, "index", "count");
#endif
            return count;
        }

        public override string GetString(byte[] bytes, int index, int count)
        {
#if CS2X_ARGUMENT_CHECKS
            if (bytes == null) CS2X.ArgumentChecks.ThrowNull("bytes");
            CheckRange(bytes.Length, index, count, "index", "count");
#endif
            char[] chars = new char[count];
            for (int i = 0; i < count; i++)
            {
                byte b = bytes[index + i];
                chars[i] = b < 0x80 ? (char)b : '?';
            }
            return new string(chars, 0, count);
        }
    }
}

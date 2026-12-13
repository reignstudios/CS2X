namespace System
{
    public struct Boolean : IEquatable<bool>
    {
        public override string ToString()
        {
            return this ? "True" : "False";
        }

        public override int GetHashCode()
        {
            return this ? 1 : 0;
        }

        public override bool Equals(object obj)
        {
            return obj is bool && (bool)obj == this;
        }

        public bool Equals(bool other)
        {
            return this == other;
        }
    }

    public struct Char : IComparable<char>, IEquatable<char>
    {
        public const char MaxValue = '\uffff';
        public const char MinValue = '\0';

        public override string ToString()
        {
            return new string(this, 1);
        }

        public override int GetHashCode()
        {
            return this;
        }

        public override bool Equals(object obj)
        {
            return obj is char && (char)obj == this;
        }

        public bool Equals(char other)
        {
            return this == other;
        }

        public int CompareTo(char other)
        {
            return this - other;
        }

        public static bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }

        public static bool IsLetter(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
        }

        public static bool IsLetterOrDigit(char c)
        {
            return IsLetter(c) || IsDigit(c);
        }

        public static bool IsWhiteSpace(char c)
        {
            return c == ' ' || (c >= '\t' && c <= '\r') || c == '\u00a0' || c == '\u0085';
        }

        public static bool IsUpper(char c)
        {
            return c >= 'A' && c <= 'Z';
        }

        public static bool IsLower(char c)
        {
            return c >= 'a' && c <= 'z';
        }

        public static char ToUpper(char c)
        {
            return IsLower(c) ? (char)(c - 32) : c;
        }

        public static char ToLower(char c)
        {
            return IsUpper(c) ? (char)(c + 32) : c;
        }
    }

    public struct SByte : IComparable<sbyte>, IEquatable<sbyte>
    {
        public const sbyte MaxValue = 127;
        public const sbyte MinValue = -128;

        public override string ToString()
        {
            return Number.Int32ToString(this);
        }

        public override int GetHashCode()
        {
            return this;
        }

        public override bool Equals(object obj)
        {
            return obj is sbyte && (sbyte)obj == this;
        }

        public bool Equals(sbyte other)
        {
            return this == other;
        }

        public int CompareTo(sbyte other)
        {
            return this - other;
        }
    }

    public struct Byte : IComparable<byte>, IEquatable<byte>
    {
        public const byte MaxValue = 255;
        public const byte MinValue = 0;

        public override string ToString()
        {
            return Number.Int32ToString(this);
        }

        public override int GetHashCode()
        {
            return this;
        }

        public override bool Equals(object obj)
        {
            return obj is byte && (byte)obj == this;
        }

        public bool Equals(byte other)
        {
            return this == other;
        }

        public int CompareTo(byte other)
        {
            return this - other;
        }
    }

    public struct Int16 : IComparable<short>, IEquatable<short>
    {
        public const short MaxValue = 32767;
        public const short MinValue = -32768;

        public override string ToString()
        {
            return Number.Int32ToString(this);
        }

        public override int GetHashCode()
        {
            return this;
        }

        public override bool Equals(object obj)
        {
            return obj is short && (short)obj == this;
        }

        public bool Equals(short other)
        {
            return this == other;
        }

        public int CompareTo(short other)
        {
            return this - other;
        }
    }

    public struct UInt16 : IComparable<ushort>, IEquatable<ushort>
    {
        public const ushort MaxValue = 65535;
        public const ushort MinValue = 0;

        public override string ToString()
        {
            return Number.Int32ToString(this);
        }

        public override int GetHashCode()
        {
            return this;
        }

        public override bool Equals(object obj)
        {
            return obj is ushort && (ushort)obj == this;
        }

        public bool Equals(ushort other)
        {
            return this == other;
        }

        public int CompareTo(ushort other)
        {
            return this - other;
        }
    }

    public struct Int32 : IComparable<int>, IEquatable<int>
    {
        public const int MaxValue = 0x7fffffff;
        public const int MinValue = unchecked((int)0x80000000);

        public override string ToString()
        {
            return Number.Int32ToString(this);
        }

        public override int GetHashCode()
        {
            return this;
        }

        public override bool Equals(object obj)
        {
            return obj is int && (int)obj == this;
        }

        public bool Equals(int other)
        {
            return this == other;
        }

        public int CompareTo(int other)
        {
            if (this < other) return -1;
            if (this > other) return 1;
            return 0;
        }

        public static int Parse(string s)
        {
            return (int)Number.ParseInt64(s);
        }
    }

    public struct UInt32 : IComparable<uint>, IEquatable<uint>
    {
        public const uint MaxValue = 0xffffffff;
        public const uint MinValue = 0;

        public override string ToString()
        {
            return Number.UInt32ToString(this, false);
        }

        public override int GetHashCode()
        {
            return (int)this;
        }

        public override bool Equals(object obj)
        {
            return obj is uint && (uint)obj == this;
        }

        public bool Equals(uint other)
        {
            return this == other;
        }

        public int CompareTo(uint other)
        {
            if (this < other) return -1;
            if (this > other) return 1;
            return 0;
        }
    }

    public struct Int64 : IComparable<long>, IEquatable<long>
    {
        public const long MaxValue = 0x7fffffffffffffffL;
        public const long MinValue = unchecked((long)0x8000000000000000L);

        public override string ToString()
        {
            return Number.Int64ToString(this);
        }

        public override int GetHashCode()
        {
            return (int)this ^ (int)(this >> 32);
        }

        public override bool Equals(object obj)
        {
            return obj is long && (long)obj == this;
        }

        public bool Equals(long other)
        {
            return this == other;
        }

        public int CompareTo(long other)
        {
            if (this < other) return -1;
            if (this > other) return 1;
            return 0;
        }

        public static long Parse(string s)
        {
            return Number.ParseInt64(s);
        }
    }

    public struct UInt64 : IComparable<ulong>, IEquatable<ulong>
    {
        public const ulong MaxValue = 0xffffffffffffffffUL;
        public const ulong MinValue = 0;

        public override string ToString()
        {
            return Number.UInt64ToString(this, false);
        }

        public override int GetHashCode()
        {
            return (int)this ^ (int)(this >> 32);
        }

        public override bool Equals(object obj)
        {
            return obj is ulong && (ulong)obj == this;
        }

        public bool Equals(ulong other)
        {
            return this == other;
        }

        public int CompareTo(ulong other)
        {
            if (this < other) return -1;
            if (this > other) return 1;
            return 0;
        }
    }

    public struct Single : IComparable<float>, IEquatable<float>
    {
        public const float MaxValue = 3.40282347E+38F;
        public const float MinValue = -3.40282347E+38F;
        public const float Epsilon = 1.401298E-45F;

        public override string ToString()
        {
            return Number.SingleToString(this);
        }

        public override int GetHashCode()
        {
            return (int)this;
        }

        public override bool Equals(object obj)
        {
            return obj is float && (float)obj == this;
        }

        public bool Equals(float other)
        {
            return this == other;
        }

        public int CompareTo(float other)
        {
            if (this < other) return -1;
            if (this > other) return 1;
            return 0;
        }

        public static bool IsNaN(float f)
        {
#pragma warning disable CS1718
            return f != f;
#pragma warning restore CS1718
        }
    }

    public struct Double : IComparable<double>, IEquatable<double>
    {
        public const double MaxValue = 1.7976931348623157E+308;
        public const double MinValue = -1.7976931348623157E+308;
        public const double Epsilon = 4.9406564584124654E-324;

        public override string ToString()
        {
            return Number.DoubleToString(this);
        }

        public override int GetHashCode()
        {
            return (int)this;
        }

        public override bool Equals(object obj)
        {
            return obj is double && (double)obj == this;
        }

        public bool Equals(double other)
        {
            return this == other;
        }

        public int CompareTo(double other)
        {
            if (this < other) return -1;
            if (this > other) return 1;
            return 0;
        }

        public static bool IsNaN(double d)
        {
#pragma warning disable CS1718
            return d != d;
#pragma warning restore CS1718
        }
    }
}

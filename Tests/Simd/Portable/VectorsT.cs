using System;
using System.Numerics;

// Vector<T> with every element type, in the numbers every target has: no float is divided by
// zero, no sum of floats depends on more digits than a float has, no ulong reaches 2^63 and
// no float has more than six digits. The files for the other vector types are this one with
// the other type.

public static class PortableT
{
    private static void Show<T>(string name, Vector<T> vector) where T : struct
    {
        Console.WriteLine(name + " = " + vector.ToString());
    }

    // The values over and over, as many as a vector has elements.
    private static T[] Wide<T>(T[] values) where T : struct
    {
        T[] wide = new T[Vector<T>.Count];
        for (int i = 0; i < wide.Length; i++) wide[i] = values[i % values.Length];
        return wide;
    }

    private static Vector<T> Of<T>(T[] values) where T : struct { return new Vector<T>(values); }
    private static Vector<T> Of<T>(T[] values, int index) where T : struct { return new Vector<T>(values, index); }
    private static Vector<T> Fill<T>(T value) where T : struct { return new Vector<T>(value); }
    private static Vector<T> With<T>(Vector<T> vector, int index, T value) where T : struct { return Vector.WithElement(vector, index, value); }

    // The same operations for every element type: written once, a copy for each.
    private static void Arithmetic<T>(string name, T[] first, T[] second, T two) where T : struct
    {
        first = Wide(first);
        second = Wide(second);
        Vector<T> a = Of(first, 0);
        Vector<T> b = Of(second);
        Vector<T> zero = Vector<T>.Zero;
        Vector<T> one = Vector<T>.One;

        Console.WriteLine("-- Vector<" + name + "> (" + Vector<T>.Count + " elements)");
        Show("a", a);
        Show("b", b);
        Show("zero", zero);
        Show("one", one);
        Show("a + b", a + b);
        Show("a - b", a - b);
        Show("a * b", a * b);
        Show("a * 2", a * two);
        Show("2 * a", two * a);
        Show("a / 2", a / two);
        Show("a / b", a / b);
        Show("abs(a - b)", Vector.Abs(a - b));
        Show("min", Vector.Min(a, b));
        Show("max", Vector.Max(a, b));
        Show("sqrt(abs(a))", Vector.SquareRoot(Vector.Abs(a)));
        Console.WriteLine("sum(a) = " + Vector.Sum(a));
        Console.WriteLine("dot(a, b) = " + Vector.Dot(a, b));
        Show("named", Vector.Subtract(Vector.Add(a, b), Vector.Multiply(Vector.Negate(a), two)));
        Show("divided", Vector.Divide(Vector.Multiply(a, two), two));

        Vector<T> less = Vector.LessThan(a, b);
        Show("select(a < b, a, b)", Vector.ConditionalSelect(less, a, b));
        Show("select(a <= b, one, zero)", Vector.ConditionalSelect(Vector.LessThanOrEqual(a, b), one, zero));
        Show("select(a > b, one, zero)", Vector.ConditionalSelect(Vector.GreaterThan(a, b), one, zero));
        Show("select(a >= b, one, zero)", Vector.ConditionalSelect(Vector.GreaterThanOrEqual(a, b), one, zero));
        Show("select(a == b, one, zero)", Vector.ConditionalSelect(Vector.Equals(a, b), one, zero));
        Console.WriteLine("less: all " + Vector.LessThanAll(a, b) + ", any " + Vector.LessThanAny(a, b));
        Console.WriteLine("less or equal: all " + Vector.LessThanOrEqualAll(a, b) + ", any " + Vector.LessThanOrEqualAny(a, b));
        Console.WriteLine("greater: all " + Vector.GreaterThanAll(a, b) + ", any " + Vector.GreaterThanAny(a, b));
        Console.WriteLine("greater or equal: all " + Vector.GreaterThanOrEqualAll(a, b) + ", any " + Vector.GreaterThanOrEqualAny(a, b));
        Console.WriteLine("equals: all " + Vector.EqualsAll(a, b) + ", any " + Vector.EqualsAny(a, b));
        Vector<T> same = Of(first);
        Console.WriteLine("a == same: " + (a == same) + ", a == b: " + (a == b) + ", a != b: " + (a != b) + ", Equals: " + a.Equals(b) + " " + a.Equals(same));

        Show("with element", With(a, Vector<T>.Count - 1, two));
        Show("a after it", a);
        Console.WriteLine("first " + a[0] + ", last " + a[Vector<T>.Count - 1]);

        T[] copy = new T[Vector<T>.Count + 2];
        (a + b).CopyTo(copy, 1);
        string text = "";
        for (int i = 0; i < copy.Length; i++) text = text + (i == 0 ? "" : " ") + copy[i];
        Console.WriteLine("copied: " + text);
        Console.WriteLine("hash equal: " + (a.GetHashCode() == same.GetHashCode()));
    }

    // -a of every element type but ulong, whose -a is 2^63 or more.
    private static void Negation<T>(T[] first) where T : struct
    {
        Show("-a", -Of(Wide(first)));
    }

    // The operators on bits, for the integer types. A target that cannot read the bits of a
    // float has them for these alone (Tests/Simd/FloatBits is the program for the others).
    private static void Bits<T>(string name, T[] first, T[] second) where T : struct
    {
        Vector<T> a = Of(Wide(first));
        Vector<T> b = Of(Wide(second));
        Vector<T> zero = Vector<T>.Zero;
        Vector<T> less = Vector.LessThan(a, b);

        Console.WriteLine("-- bits of Vector<" + name + ">");
        Show("a & b", a & b);
        Show("a | b", a | b);
        Show("a ^ b", a ^ b);
        Show("a & mask", a & less);
        Show("a | zero", a | zero);
        Show("a ^ a", a ^ a);
        Show("and not", Vector.AndNot(a, less));
        Show("named", Vector.Xor(Vector.BitwiseOr(a, b), Vector.BitwiseAnd(a, b)));
        Show("~(~a)", Vector.OnesComplement(~a));
        Show("a / (b | 1)", a / (b | Vector<T>.One));
        Console.WriteLine("~zero == all bits set: " + (~zero == Vector<T>.AllBitsSet) + " " + Vector.EqualsAll(Vector.Equals(a, a), Vector<T>.AllBitsSet));
    }

    // Integers wrap around where a result does not fit, as in C#, on every target.
    private static void Wrapping()
    {
        Console.WriteLine("-- Vector wrapping");
        Show("int max + 1", Fill(int.MaxValue) + Vector<int>.One);
        Show("int min - 1", Fill(int.MinValue) - Vector<int>.One);
        Show("-int min", -Fill(int.MinValue));
        Show("abs(int min)", Vector.Abs(Fill(int.MinValue)));
        Show("int 65537 * 65537", Fill(65537) * Fill(65537));
        Show("ushort 65535 * 65535", Fill((ushort)65535) * Fill((ushort)65535));
        Show("short 300 * 300", Fill((short)300) * Fill((short)300));
        Show("sbyte 100 + 100", Fill((sbyte)100) + Fill((sbyte)100));
        Show("sbyte -128 - 1", Fill((sbyte)-128) - Vector<sbyte>.One);
        Show("abs(sbyte -128)", Vector.Abs(Fill((sbyte)-128)));
        Show("byte 200 + 100", Fill((byte)200) + Fill((byte)100));
        Show("byte 16 * 17", Fill((byte)16) * Fill((byte)17));
        Show("-byte 1", -Vector<byte>.One);
        Show("~byte 1", ~Vector<byte>.One);
        Show("uint 0 - 1", Vector<uint>.Zero - Vector<uint>.One);
        Show("uint 65537 * 65537", Fill(65537u) * Fill(65537u));
        Show("~uint 1", ~Vector<uint>.One);
        Show("long max + 1", Fill(long.MaxValue) + Vector<long>.One);
        Show("long * long", Fill(4000000000L) * Fill(4000000000L));
        Show("abs(long min + 1)", Vector.Abs(Fill(long.MinValue + 1)));
        Console.WriteLine("sum of bytes: " + Vector.Sum(Fill((byte)200)) + ", of shorts: " + Vector.Sum(Fill((short)30000)) + ", of uints: " + Vector.Sum(Fill(4000000000u)));
        Console.WriteLine("dot of ushorts: " + Vector.Dot(Fill((ushort)60000), Fill((ushort)3)) + ", of ints: " + Vector.Dot(Fill(65537), Fill(65537)));
        Show("uint max > 1", Vector.ConditionalSelect(Vector.GreaterThan(Fill(uint.MaxValue), Vector<uint>.One), Vector<uint>.One, Vector<uint>.Zero));
        Show("int -1 > 1", Vector.ConditionalSelect(Vector.GreaterThan(Fill(-1), Vector<int>.One), Vector<int>.One, Vector<int>.Zero));
        Show("byte 200 > 100", Vector.ConditionalSelect(Vector.GreaterThan(Fill((byte)200), Fill((byte)100)), Vector<byte>.One, Vector<byte>.Zero));
        Show("sbyte -56 > 100", Vector.ConditionalSelect(Vector.GreaterThan(Fill((sbyte)-56), Fill((sbyte)100)), Vector<sbyte>.One, Vector<sbyte>.Zero));
        Show("ushort 40000 > 100", Vector.ConditionalSelect(Vector.GreaterThan(Fill((ushort)40000), Fill((ushort)100)), Vector<ushort>.One, Vector<ushort>.Zero));
        Show("long min < -1", Vector.ConditionalSelect(Vector.LessThan(Fill(long.MinValue), Fill(-1L)), Vector<long>.One, Vector<long>.Zero));
        Show("min(uint max, 1)", Vector.Min(Fill(uint.MaxValue), Vector<uint>.One));
        Show("max(ushort max, 1)", Vector.Max(Fill(ushort.MaxValue), Vector<ushort>.One));
        Show("min(sbyte -128, 1)", Vector.Min(Fill((sbyte)-128), Vector<sbyte>.One));
        Show("max(long min, -1)", Vector.Max(Fill(long.MinValue), Fill(-1L)));
    }

    public static void Run()
    {
        sbyte[] sbytes = { 1, -2, 3, -4, 5, -6, 7, -8, 9, -10, 11, -12, 13, -14, 15, -16 };
        sbyte[] sbytes2 = { 3, 3, 3, 3, -5, -5, -5, -5, 9, 9, 9, 9, 1, 1, -1, -1 };
        byte[] bytes = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 250 };
        byte[] bytes2 = { 3, 3, 3, 3, 5, 5, 5, 5, 9, 9, 9, 9, 200, 200, 200, 200 };
        short[] shorts = { 1, -2, 300, -400, 5000, -6000, 7, -8 };
        short[] shorts2 = { 3, 3, -5, -5, 5000, 9, 7, -1 };
        ushort[] ushorts = { 1, 2, 300, 400, 5000, 60000, 7, 8 };
        ushort[] ushorts2 = { 3, 3, 5, 5, 5000, 9, 40000, 1 };
        int[] ints = { 1, -2, 300000, -400000 };
        int[] ints2 = { 3, -2, -5, 70000 };
        uint[] uints = { 1, 2, 300000, 4000000000 };
        uint[] uints2 = { 3, 2, 5, 70000 };
        long[] longs = { 5000000000, -6 };
        long[] longs2 = { -3, 7000000000 };
        ulong[] ulongs = { 5000000000, 3000000000000 };
        ulong[] ulongs2 = { 3, 7000 };
        float[] floats = { 2.25f, -4.0f, 6.25f, -0.25f };
        float[] floats2 = { 1.5f, -2.0f, -2.5f, 0.5f };
        double[] doubles = { 2.25, -4.0 };
        double[] doubles2 = { 1.5, -2.0 };

        Arithmetic("sbyte", sbytes, sbytes2, (sbyte)2);
        Arithmetic("byte", bytes, bytes2, (byte)2);
        Arithmetic("short", shorts, shorts2, (short)2);
        Arithmetic("ushort", ushorts, ushorts2, (ushort)2);
        Arithmetic("int", ints, ints2, 2);
        Arithmetic("uint", uints, uints2, 2u);
        Arithmetic("long", longs, longs2, 2L);
        Arithmetic("ulong", ulongs, ulongs2, 2ul);
        Arithmetic("float", floats, floats2, 2.0f);
        Arithmetic("double", doubles, doubles2, 2.0);

        Console.WriteLine("-- negation of Vector");
        Negation(sbytes);
        Negation(bytes);
        Negation(shorts);
        Negation(ushorts);
        Negation(ints);
        Negation(uints);
        Negation(longs);
        Negation(floats);
        Negation(doubles);

        Bits("sbyte", sbytes, sbytes2);
        Bits("byte", bytes, bytes2);
        Bits("short", shorts, shorts2);
        Bits("ushort", ushorts, ushorts2);
        Bits("int", ints, ints2);
        Bits("uint", uints, uints2);
        Bits("long", longs, longs2);
        Bits("ulong", ulongs, ulongs2);
        Wrapping();
    }
}

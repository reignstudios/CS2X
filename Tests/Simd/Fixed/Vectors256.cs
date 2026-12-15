using System;
using System.Runtime.Intrinsics;

// Vector256<T> with every element type: Vectors128.cs with the other type.

public static class Vectors256
{
    private static void Show<T>(string name, Vector256<T> vector) where T : struct
    {
        Console.WriteLine(name + " = " + vector.ToString());
    }

    // The values over and over, as many as a vector has elements.
    private static T[] Wide<T>(T[] values) where T : struct
    {
        T[] wide = new T[Vector256<T>.Count];
        for (int i = 0; i < wide.Length; i++) wide[i] = values[i % values.Length];
        return wide;
    }

    // The same operations for every element type: written once, a copy for each.
    private static void Common<T>(string name, T[] first, T[] second, T two) where T : struct
    {
        first = Wide(first);
        second = Wide(second);
        Vector256<T> a = Vector256.Create(first, 0);
        Vector256<T> b = Vector256.Create(second);
        Vector256<T> zero = Vector256<T>.Zero;
        Vector256<T> one = Vector256<T>.One;

        Console.WriteLine("-- Vector256<" + name + "> (" + Vector256<T>.Count + " elements)");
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
        Show("a / b|1", a / (b | one));
        Show("-a", -a);
        Show("abs(a - b)", Vector256.Abs(a - b));
        Show("min", Vector256.Min(a, b));
        Show("max", Vector256.Max(a, b));
        Show("sqrt(abs(a))", Vector256.Sqrt(Vector256.Abs(a)));
        Console.WriteLine("sum(a) = " + Vector256.Sum(a));
        Console.WriteLine("dot(a, b) = " + Vector256.Dot(a, b));
        Show("named", Vector256.Subtract(Vector256.Add(a, b), Vector256.Multiply(Vector256.Negate(a), two)));

        Vector256<T> less = Vector256.LessThan(a, b);
        Show("select(a < b, a, b)", Vector256.ConditionalSelect(less, a, b));
        Show("select(a <= b, one, zero)", Vector256.ConditionalSelect(Vector256.LessThanOrEqual(a, b), one, zero));
        Show("select(a > b, one, zero)", Vector256.ConditionalSelect(Vector256.GreaterThan(a, b), one, zero));
        Show("select(a >= b, one, zero)", Vector256.ConditionalSelect(Vector256.GreaterThanOrEqual(a, b), one, zero));
        Show("select(a == b, one, zero)", Vector256.ConditionalSelect(Vector256.Equals(a, b), one, zero));
        Console.WriteLine("less: all " + Vector256.LessThanAll(a, b) + ", any " + Vector256.LessThanAny(a, b));
        Console.WriteLine("less or equal: all " + Vector256.LessThanOrEqualAll(a, b) + ", any " + Vector256.LessThanOrEqualAny(a, b));
        Console.WriteLine("greater: all " + Vector256.GreaterThanAll(a, b) + ", any " + Vector256.GreaterThanAny(a, b));
        Console.WriteLine("greater or equal: all " + Vector256.GreaterThanOrEqualAll(a, b) + ", any " + Vector256.GreaterThanOrEqualAny(a, b));
        Console.WriteLine("equals: all " + Vector256.EqualsAll(a, b) + ", any " + Vector256.EqualsAny(a, b));
        Vector256<T> same = Vector256.Create(first);
        Console.WriteLine("a == same: " + (a == same) + ", a == b: " + (a == b) + ", a != b: " + (a != b) + ", Equals: " + a.Equals(b));

        Show("a & mask", a & less);
        Show("a | zero", a | zero);
        Show("a ^ a", a ^ a);
        Show("and not", Vector256.AndNot(a, less));
        Console.WriteLine("~zero == all bits set: " + Vector256.EqualsAll(Vector256.Equals(~zero, Vector256<T>.AllBitsSet), Vector256.Equals(a, a)));

        Show("with element", a.WithElement(Vector256<T>.Count - 1, two));
        Console.WriteLine("first " + a[0] + " " + a.ToScalar() + ", last " + a.GetElement(Vector256<T>.Count - 1));

        T[] copy = new T[Vector256<T>.Count + 2];
        (a + b).CopyTo(copy, 1);
        string text = "";
        for (int i = 0; i < copy.Length; i++) text = text + (i == 0 ? "" : " ") + copy[i];
        Console.WriteLine("copied: " + text);
        b.CopyTo(copy);
        Console.WriteLine("copied to the start: " + copy[0] + " " + copy[Vector256<T>.Count - 1] + " " + copy[Vector256<T>.Count]);
        Console.WriteLine("hash equal: " + (a.GetHashCode() == same.GetHashCode()));
    }

    // Integers wrap around where a result does not fit, as in C#.
    private static void Wrapping()
    {
        Console.WriteLine("-- Vector256 wrapping");
        Show("int max + 1", Vector256.Create(int.MaxValue) + Vector256<int>.One);
        Show("int min - 1", Vector256.Create(int.MinValue) - Vector256<int>.One);
        Show("-int min", -Vector256.Create(int.MinValue));
        Show("abs(int min)", Vector256.Abs(Vector256.Create(int.MinValue)));
        Show("int 65537 * 65537", Vector256.Create(65537) * Vector256.Create(65537));
        Show("ushort 65535 * 65535", Vector256.Create((ushort)65535) * Vector256.Create((ushort)65535));
        Show("short 300 * 300", Vector256.Create((short)300) * Vector256.Create((short)300));
        Show("sbyte 100 + 100", Vector256.Create((sbyte)100) + Vector256.Create((sbyte)100));
        Show("sbyte -128 - 1", Vector256.Create((sbyte)-128) - Vector256<sbyte>.One);
        Show("abs(sbyte -128)", Vector256.Abs(Vector256.Create((sbyte)-128)));
        Show("byte 200 + 100", Vector256.Create((byte)200) + Vector256.Create((byte)100));
        Show("byte 16 * 17", Vector256.Create((byte)16) * Vector256.Create((byte)17));
        Show("-byte 1", -Vector256<byte>.One);
        Show("uint 0 - 1", Vector256<uint>.Zero - Vector256<uint>.One);
        Show("uint 65537 * 65537", Vector256.Create(65537u) * Vector256.Create(65537u));
        Show("long max + 1", Vector256.Create(long.MaxValue) + Vector256<long>.One);
        Show("long * long", Vector256.Create(4000000000L) * Vector256.Create(4000000000L));
        Show("abs(long min + 1)", Vector256.Abs(Vector256.Create(long.MinValue + 1)));
        Show("ulong 0 - 1", Vector256<ulong>.Zero - Vector256<ulong>.One);
        Show("uint max > 1", Vector256.ConditionalSelect(Vector256.GreaterThan(Vector256.Create(uint.MaxValue), Vector256<uint>.One), Vector256<uint>.One, Vector256<uint>.Zero));
        Show("int -1 > 1", Vector256.ConditionalSelect(Vector256.GreaterThan(Vector256.Create(-1), Vector256<int>.One), Vector256<int>.One, Vector256<int>.Zero));
        Show("byte 200 > 100", Vector256.ConditionalSelect(Vector256.GreaterThan(Vector256.Create((byte)200), Vector256.Create((byte)100)), Vector256<byte>.One, Vector256<byte>.Zero));
        Show("byte 200 <= 100", Vector256.ConditionalSelect(Vector256.LessThanOrEqual(Vector256.Create((byte)200), Vector256.Create((byte)100)), Vector256<byte>.One, Vector256<byte>.Zero));
        Show("sbyte -56 > 100", Vector256.ConditionalSelect(Vector256.GreaterThan(Vector256.Create((sbyte)-56), Vector256.Create((sbyte)100)), Vector256<sbyte>.One, Vector256<sbyte>.Zero));
        Show("ushort 40000 > 100", Vector256.ConditionalSelect(Vector256.GreaterThan(Vector256.Create((ushort)40000), Vector256.Create((ushort)100)), Vector256<ushort>.One, Vector256<ushort>.Zero));
        Show("ushort 40000 >= 40000", Vector256.ConditionalSelect(Vector256.GreaterThanOrEqual(Vector256.Create((ushort)40000), Vector256.Create((ushort)40000)), Vector256<ushort>.One, Vector256<ushort>.Zero));
        Show("ulong max > 1", Vector256.ConditionalSelect(Vector256.GreaterThan(Vector256.Create(ulong.MaxValue), Vector256<ulong>.One), Vector256<ulong>.One, Vector256<ulong>.Zero));
        Show("long min < -1", Vector256.ConditionalSelect(Vector256.LessThan(Vector256.Create(long.MinValue), Vector256.Create(-1L)), Vector256<long>.One, Vector256<long>.Zero));
        Show("min(uint max, 1)", Vector256.Min(Vector256.Create(uint.MaxValue), Vector256<uint>.One));
        Show("max(ushort max, 1)", Vector256.Max(Vector256.Create(ushort.MaxValue), Vector256<ushort>.One));
        Show("min(sbyte -128, 1)", Vector256.Min(Vector256.Create((sbyte)-128), Vector256<sbyte>.One));
        Show("max(long min, -1)", Vector256.Max(Vector256.Create(long.MinValue), Vector256.Create(-1L)));
        Show("min(ulong max, 1)", Vector256.Min(Vector256.Create(ulong.MaxValue), Vector256<ulong>.One));
    }

    // Floats: what is not a number, the two zeros, and sums that depend on their order.
    private static void Floats()
    {
        Console.WriteLine("-- Vector256 floats");
        float none = 0;
        float nan = none / none;
        Vector256<float> a = Vector256.Create(Wide(new float[] { 1.5f, nan, -0.0f, 1e30f }));
        Vector256<float> b = Vector256.Create(Wide(new float[] { nan, 2.5f, 0.0f, 1e30f }));
        Vector256<float> one = Vector256<float>.One;
        Vector256<float> zero = Vector256<float>.Zero;
        int last = Vector256<float>.Count - 1;

        Vector256<float> same = a;
        Console.WriteLine("a == same: " + (a == same) + ", any: " + Vector256.EqualsAny(a, same));
        Show("select(a == a, one, zero)", Vector256.ConditionalSelect(Vector256.Equals(a, a), one, zero));
        Show("select(a < b, one, zero)", Vector256.ConditionalSelect(Vector256.LessThan(a, b), one, zero));
        Show("select(a >= b, one, zero)", Vector256.ConditionalSelect(Vector256.GreaterThanOrEqual(a, b), one, zero));
        Console.WriteLine("1 / -a: " + (1 / (-a)[last]) + ", 1 / abs(a): " + (1 / Vector256.Abs(a)[last]));
        Show("a * a", Vector256.Create(1e30f) * Vector256.Create(1e30f));
        Show("1 / 0", one / zero);

        Vector256<float> parts = Vector256.Create(Wide(new float[] { 1e8f, 1.0f, -1e8f, 1.0f }));
        Console.WriteLine("sum in order: " + Vector256.Sum(parts));
        Console.WriteLine("dot in order: " + Vector256.Dot(parts, one));

        Vector256<double> d = Vector256.Create(Wide(new double[] { 2.0, 0.1 }));
        Show("sqrt", Vector256.Sqrt(d));
        Show("d * d - d", d * d - d);
        Show("sqrt(float)", Vector256.Sqrt(Vector256.Create(2.0f)));
    }

    public static void Run()
    {
        Common("sbyte", new sbyte[] { 1, -2, 3, -4, 5, -6, 7, -8, 9, -10, 11, -12, 13, -14, 15, -16 }, new sbyte[] { 3, 3, 3, 3, -5, -5, -5, -5, 9, 9, 9, 9, 0, 0, 0, 0 }, (sbyte)2);
        Common("byte", new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 250 }, new byte[] { 3, 3, 3, 3, 5, 5, 5, 5, 9, 9, 9, 9, 200, 200, 200, 200 }, (byte)2);
        Common("short", new short[] { 1, -2, 300, -400, 5000, -6000, 7, -8 }, new short[] { 3, 3, -5, -5, 5000, 9, 0, 0 }, (short)2);
        Common("ushort", new ushort[] { 1, 2, 300, 400, 5000, 60000, 7, 8 }, new ushort[] { 3, 3, 5, 5, 5000, 9, 40000, 0 }, (ushort)2);
        Common("int", new int[] { 1, -2, 300000, -400000 }, new int[] { 3, -2, -5, 70000 }, 2);
        Common("uint", new uint[] { 1, 2, 300000, 4000000000 }, new uint[] { 3, 2, 5, 70000 }, 2u);
        Common("long", new long[] { 5000000000, -6 }, new long[] { -3, 7000000000 }, 2L);
        Common("ulong", new ulong[] { 5000000000, 18000000000000000000 }, new ulong[] { 3, 7000000000 }, 2ul);
        Common("float", new float[] { 1.5f, -2.25f, 300.0f, -0.125f }, new float[] { 3.0f, -2.25f, -5.5f, 64.0f }, 2.0f);
        Common("double", new double[] { 1.5, -2.25 }, new double[] { -3.0, 6.5 }, 2.0);
        Wrapping();
        Floats();
    }
}

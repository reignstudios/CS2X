using System;
using System.Runtime.Intrinsics;

// Vector64<T> with every element type: Vectors128.cs with the other type.

public static class Vectors64
{
    private static void Show<T>(string name, Vector64<T> vector) where T : struct
    {
        Console.WriteLine(name + " = " + vector.ToString());
    }

    // The values over and over, as many as a vector has elements.
    private static T[] Wide<T>(T[] values) where T : struct
    {
        T[] wide = new T[Vector64<T>.Count];
        for (int i = 0; i < wide.Length; i++) wide[i] = values[i % values.Length];
        return wide;
    }

    // The same operations for every element type: written once, a copy for each.
    private static void Common<T>(string name, T[] first, T[] second, T two) where T : struct
    {
        first = Wide(first);
        second = Wide(second);
        Vector64<T> a = Vector64.Create(first, 0);
        Vector64<T> b = Vector64.Create(second);
        Vector64<T> zero = Vector64<T>.Zero;
        Vector64<T> one = Vector64<T>.One;

        Console.WriteLine("-- Vector64<" + name + "> (" + Vector64<T>.Count + " elements)");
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
        Show("abs(a - b)", Vector64.Abs(a - b));
        Show("min", Vector64.Min(a, b));
        Show("max", Vector64.Max(a, b));
        Show("sqrt(abs(a))", Vector64.Sqrt(Vector64.Abs(a)));
        Console.WriteLine("sum(a) = " + Vector64.Sum(a));
        Console.WriteLine("dot(a, b) = " + Vector64.Dot(a, b));
        Show("named", Vector64.Subtract(Vector64.Add(a, b), Vector64.Multiply(Vector64.Negate(a), two)));

        Vector64<T> less = Vector64.LessThan(a, b);
        Show("select(a < b, a, b)", Vector64.ConditionalSelect(less, a, b));
        Show("select(a <= b, one, zero)", Vector64.ConditionalSelect(Vector64.LessThanOrEqual(a, b), one, zero));
        Show("select(a > b, one, zero)", Vector64.ConditionalSelect(Vector64.GreaterThan(a, b), one, zero));
        Show("select(a >= b, one, zero)", Vector64.ConditionalSelect(Vector64.GreaterThanOrEqual(a, b), one, zero));
        Show("select(a == b, one, zero)", Vector64.ConditionalSelect(Vector64.Equals(a, b), one, zero));
        Console.WriteLine("less: all " + Vector64.LessThanAll(a, b) + ", any " + Vector64.LessThanAny(a, b));
        Console.WriteLine("less or equal: all " + Vector64.LessThanOrEqualAll(a, b) + ", any " + Vector64.LessThanOrEqualAny(a, b));
        Console.WriteLine("greater: all " + Vector64.GreaterThanAll(a, b) + ", any " + Vector64.GreaterThanAny(a, b));
        Console.WriteLine("greater or equal: all " + Vector64.GreaterThanOrEqualAll(a, b) + ", any " + Vector64.GreaterThanOrEqualAny(a, b));
        Console.WriteLine("equals: all " + Vector64.EqualsAll(a, b) + ", any " + Vector64.EqualsAny(a, b));
        Vector64<T> same = Vector64.Create(first);
        Console.WriteLine("a == same: " + (a == same) + ", a == b: " + (a == b) + ", a != b: " + (a != b) + ", Equals: " + a.Equals(b));

        Show("a & mask", a & less);
        Show("a | zero", a | zero);
        Show("a ^ a", a ^ a);
        Show("and not", Vector64.AndNot(a, less));
        Console.WriteLine("~zero == all bits set: " + Vector64.EqualsAll(Vector64.Equals(~zero, Vector64<T>.AllBitsSet), Vector64.Equals(a, a)));

        Show("with element", a.WithElement(Vector64<T>.Count - 1, two));
        Console.WriteLine("first " + a[0] + " " + a.ToScalar() + ", last " + a.GetElement(Vector64<T>.Count - 1));

        T[] copy = new T[Vector64<T>.Count + 2];
        (a + b).CopyTo(copy, 1);
        string text = "";
        for (int i = 0; i < copy.Length; i++) text = text + (i == 0 ? "" : " ") + copy[i];
        Console.WriteLine("copied: " + text);
        b.CopyTo(copy);
        Console.WriteLine("copied to the start: " + copy[0] + " " + copy[Vector64<T>.Count - 1] + " " + copy[Vector64<T>.Count]);
        Console.WriteLine("hash equal: " + (a.GetHashCode() == same.GetHashCode()));
    }

    // Integers wrap around where a result does not fit, as in C#.
    private static void Wrapping()
    {
        Console.WriteLine("-- Vector64 wrapping");
        Show("int max + 1", Vector64.Create(int.MaxValue) + Vector64<int>.One);
        Show("int min - 1", Vector64.Create(int.MinValue) - Vector64<int>.One);
        Show("-int min", -Vector64.Create(int.MinValue));
        Show("abs(int min)", Vector64.Abs(Vector64.Create(int.MinValue)));
        Show("int 65537 * 65537", Vector64.Create(65537) * Vector64.Create(65537));
        Show("ushort 65535 * 65535", Vector64.Create((ushort)65535) * Vector64.Create((ushort)65535));
        Show("short 300 * 300", Vector64.Create((short)300) * Vector64.Create((short)300));
        Show("sbyte 100 + 100", Vector64.Create((sbyte)100) + Vector64.Create((sbyte)100));
        Show("sbyte -128 - 1", Vector64.Create((sbyte)-128) - Vector64<sbyte>.One);
        Show("abs(sbyte -128)", Vector64.Abs(Vector64.Create((sbyte)-128)));
        Show("byte 200 + 100", Vector64.Create((byte)200) + Vector64.Create((byte)100));
        Show("byte 16 * 17", Vector64.Create((byte)16) * Vector64.Create((byte)17));
        Show("-byte 1", -Vector64<byte>.One);
        Show("uint 0 - 1", Vector64<uint>.Zero - Vector64<uint>.One);
        Show("uint 65537 * 65537", Vector64.Create(65537u) * Vector64.Create(65537u));
        Show("long max + 1", Vector64.Create(long.MaxValue) + Vector64<long>.One);
        Show("long * long", Vector64.Create(4000000000L) * Vector64.Create(4000000000L));
        Show("abs(long min + 1)", Vector64.Abs(Vector64.Create(long.MinValue + 1)));
        Show("ulong 0 - 1", Vector64<ulong>.Zero - Vector64<ulong>.One);
        Show("uint max > 1", Vector64.ConditionalSelect(Vector64.GreaterThan(Vector64.Create(uint.MaxValue), Vector64<uint>.One), Vector64<uint>.One, Vector64<uint>.Zero));
        Show("int -1 > 1", Vector64.ConditionalSelect(Vector64.GreaterThan(Vector64.Create(-1), Vector64<int>.One), Vector64<int>.One, Vector64<int>.Zero));
        Show("byte 200 > 100", Vector64.ConditionalSelect(Vector64.GreaterThan(Vector64.Create((byte)200), Vector64.Create((byte)100)), Vector64<byte>.One, Vector64<byte>.Zero));
        Show("byte 200 <= 100", Vector64.ConditionalSelect(Vector64.LessThanOrEqual(Vector64.Create((byte)200), Vector64.Create((byte)100)), Vector64<byte>.One, Vector64<byte>.Zero));
        Show("sbyte -56 > 100", Vector64.ConditionalSelect(Vector64.GreaterThan(Vector64.Create((sbyte)-56), Vector64.Create((sbyte)100)), Vector64<sbyte>.One, Vector64<sbyte>.Zero));
        Show("ushort 40000 > 100", Vector64.ConditionalSelect(Vector64.GreaterThan(Vector64.Create((ushort)40000), Vector64.Create((ushort)100)), Vector64<ushort>.One, Vector64<ushort>.Zero));
        Show("ushort 40000 >= 40000", Vector64.ConditionalSelect(Vector64.GreaterThanOrEqual(Vector64.Create((ushort)40000), Vector64.Create((ushort)40000)), Vector64<ushort>.One, Vector64<ushort>.Zero));
        Show("ulong max > 1", Vector64.ConditionalSelect(Vector64.GreaterThan(Vector64.Create(ulong.MaxValue), Vector64<ulong>.One), Vector64<ulong>.One, Vector64<ulong>.Zero));
        Show("long min < -1", Vector64.ConditionalSelect(Vector64.LessThan(Vector64.Create(long.MinValue), Vector64.Create(-1L)), Vector64<long>.One, Vector64<long>.Zero));
        Show("min(uint max, 1)", Vector64.Min(Vector64.Create(uint.MaxValue), Vector64<uint>.One));
        Show("max(ushort max, 1)", Vector64.Max(Vector64.Create(ushort.MaxValue), Vector64<ushort>.One));
        Show("min(sbyte -128, 1)", Vector64.Min(Vector64.Create((sbyte)-128), Vector64<sbyte>.One));
        Show("max(long min, -1)", Vector64.Max(Vector64.Create(long.MinValue), Vector64.Create(-1L)));
        Show("min(ulong max, 1)", Vector64.Min(Vector64.Create(ulong.MaxValue), Vector64<ulong>.One));
    }

    // Floats: what is not a number, the two zeros, and sums that depend on their order.
    private static void Floats()
    {
        Console.WriteLine("-- Vector64 floats");
        float none = 0;
        float nan = none / none;
        Vector64<float> a = Vector64.Create(Wide(new float[] { 1.5f, nan, -0.0f, 1e30f }));
        Vector64<float> b = Vector64.Create(Wide(new float[] { nan, 2.5f, 0.0f, 1e30f }));
        Vector64<float> one = Vector64<float>.One;
        Vector64<float> zero = Vector64<float>.Zero;
        int last = Vector64<float>.Count - 1;

        Vector64<float> same = a;
        Console.WriteLine("a == same: " + (a == same) + ", any: " + Vector64.EqualsAny(a, same));
        Show("select(a == a, one, zero)", Vector64.ConditionalSelect(Vector64.Equals(a, a), one, zero));
        Show("select(a < b, one, zero)", Vector64.ConditionalSelect(Vector64.LessThan(a, b), one, zero));
        Show("select(a >= b, one, zero)", Vector64.ConditionalSelect(Vector64.GreaterThanOrEqual(a, b), one, zero));
        Console.WriteLine("1 / -a: " + (1 / (-a)[last]) + ", 1 / abs(a): " + (1 / Vector64.Abs(a)[last]));
        Show("a * a", Vector64.Create(1e30f) * Vector64.Create(1e30f));
        Show("1 / 0", one / zero);

        Vector64<float> parts = Vector64.Create(Wide(new float[] { 1e8f, 1.0f, -1e8f, 1.0f }));
        Console.WriteLine("sum in order: " + Vector64.Sum(parts));
        Console.WriteLine("dot in order: " + Vector64.Dot(parts, one));

        Vector64<double> d = Vector64.Create(Wide(new double[] { 2.0, 0.1 }));
        Show("sqrt", Vector64.Sqrt(d));
        Show("d * d - d", d * d - d);
        Show("sqrt(float)", Vector64.Sqrt(Vector64.Create(2.0f)));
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

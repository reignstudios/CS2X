using System;
using System.Runtime.Intrinsics;

// Vector128<T> with every element type. The files for the other widths are this one with the
// other type: what a width does must not depend on what the build computes it with.

public static class Vectors128
{
    private static void Show<T>(string name, Vector128<T> vector) where T : struct
    {
        Console.WriteLine(name + " = " + vector.ToString());
    }

    // The values over and over, as many as a vector has elements.
    private static T[] Wide<T>(T[] values) where T : struct
    {
        T[] wide = new T[Vector128<T>.Count];
        for (int i = 0; i < wide.Length; i++) wide[i] = values[i % values.Length];
        return wide;
    }

    // The same operations for every element type: written once, a copy for each.
    private static void Common<T>(string name, T[] first, T[] second, T two) where T : struct
    {
        first = Wide(first);
        second = Wide(second);
        Vector128<T> a = Vector128.Create(first, 0);
        Vector128<T> b = Vector128.Create(second);
        Vector128<T> zero = Vector128<T>.Zero;
        Vector128<T> one = Vector128<T>.One;

        Console.WriteLine("-- Vector128<" + name + "> (" + Vector128<T>.Count + " elements)");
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
        Show("abs(a - b)", Vector128.Abs(a - b));
        Show("min", Vector128.Min(a, b));
        Show("max", Vector128.Max(a, b));
        Show("sqrt(abs(a))", Vector128.Sqrt(Vector128.Abs(a)));
        Console.WriteLine("sum(a) = " + Vector128.Sum(a));
        Console.WriteLine("dot(a, b) = " + Vector128.Dot(a, b));
        Show("named", Vector128.Subtract(Vector128.Add(a, b), Vector128.Multiply(Vector128.Negate(a), two)));

        Vector128<T> less = Vector128.LessThan(a, b);
        Show("select(a < b, a, b)", Vector128.ConditionalSelect(less, a, b));
        Show("select(a <= b, one, zero)", Vector128.ConditionalSelect(Vector128.LessThanOrEqual(a, b), one, zero));
        Show("select(a > b, one, zero)", Vector128.ConditionalSelect(Vector128.GreaterThan(a, b), one, zero));
        Show("select(a >= b, one, zero)", Vector128.ConditionalSelect(Vector128.GreaterThanOrEqual(a, b), one, zero));
        Show("select(a == b, one, zero)", Vector128.ConditionalSelect(Vector128.Equals(a, b), one, zero));
        Console.WriteLine("less: all " + Vector128.LessThanAll(a, b) + ", any " + Vector128.LessThanAny(a, b));
        Console.WriteLine("less or equal: all " + Vector128.LessThanOrEqualAll(a, b) + ", any " + Vector128.LessThanOrEqualAny(a, b));
        Console.WriteLine("greater: all " + Vector128.GreaterThanAll(a, b) + ", any " + Vector128.GreaterThanAny(a, b));
        Console.WriteLine("greater or equal: all " + Vector128.GreaterThanOrEqualAll(a, b) + ", any " + Vector128.GreaterThanOrEqualAny(a, b));
        Console.WriteLine("equals: all " + Vector128.EqualsAll(a, b) + ", any " + Vector128.EqualsAny(a, b));
        Vector128<T> same = Vector128.Create(first);
        Console.WriteLine("a == same: " + (a == same) + ", a == b: " + (a == b) + ", a != b: " + (a != b) + ", Equals: " + a.Equals(b));

        Show("a & mask", a & less);
        Show("a | zero", a | zero);
        Show("a ^ a", a ^ a);
        Show("and not", Vector128.AndNot(a, less));
        Console.WriteLine("~zero == all bits set: " + Vector128.EqualsAll(Vector128.Equals(~zero, Vector128<T>.AllBitsSet), Vector128.Equals(a, a)));

        Show("with element", a.WithElement(Vector128<T>.Count - 1, two));
        Console.WriteLine("first " + a[0] + " " + a.ToScalar() + ", last " + a.GetElement(Vector128<T>.Count - 1));

        T[] copy = new T[Vector128<T>.Count + 2];
        (a + b).CopyTo(copy, 1);
        string text = "";
        for (int i = 0; i < copy.Length; i++) text = text + (i == 0 ? "" : " ") + copy[i];
        Console.WriteLine("copied: " + text);
        b.CopyTo(copy);
        Console.WriteLine("copied to the start: " + copy[0] + " " + copy[Vector128<T>.Count - 1] + " " + copy[Vector128<T>.Count]);
        Console.WriteLine("hash equal: " + (a.GetHashCode() == same.GetHashCode()));
    }

    // Integers wrap around where a result does not fit, as in C#.
    private static void Wrapping()
    {
        Console.WriteLine("-- Vector128 wrapping");
        Show("int max + 1", Vector128.Create(int.MaxValue) + Vector128<int>.One);
        Show("int min - 1", Vector128.Create(int.MinValue) - Vector128<int>.One);
        Show("-int min", -Vector128.Create(int.MinValue));
        Show("abs(int min)", Vector128.Abs(Vector128.Create(int.MinValue)));
        Show("int 65537 * 65537", Vector128.Create(65537) * Vector128.Create(65537));
        Show("ushort 65535 * 65535", Vector128.Create((ushort)65535) * Vector128.Create((ushort)65535));
        Show("short 300 * 300", Vector128.Create((short)300) * Vector128.Create((short)300));
        Show("sbyte 100 + 100", Vector128.Create((sbyte)100) + Vector128.Create((sbyte)100));
        Show("sbyte -128 - 1", Vector128.Create((sbyte)-128) - Vector128<sbyte>.One);
        Show("abs(sbyte -128)", Vector128.Abs(Vector128.Create((sbyte)-128)));
        Show("byte 200 + 100", Vector128.Create((byte)200) + Vector128.Create((byte)100));
        Show("byte 16 * 17", Vector128.Create((byte)16) * Vector128.Create((byte)17));
        Show("-byte 1", -Vector128<byte>.One);
        Show("uint 0 - 1", Vector128<uint>.Zero - Vector128<uint>.One);
        Show("uint 65537 * 65537", Vector128.Create(65537u) * Vector128.Create(65537u));
        Show("long max + 1", Vector128.Create(long.MaxValue) + Vector128<long>.One);
        Show("long * long", Vector128.Create(4000000000L) * Vector128.Create(4000000000L));
        Show("abs(long min + 1)", Vector128.Abs(Vector128.Create(long.MinValue + 1)));
        Show("ulong 0 - 1", Vector128<ulong>.Zero - Vector128<ulong>.One);
        Show("uint max > 1", Vector128.ConditionalSelect(Vector128.GreaterThan(Vector128.Create(uint.MaxValue), Vector128<uint>.One), Vector128<uint>.One, Vector128<uint>.Zero));
        Show("int -1 > 1", Vector128.ConditionalSelect(Vector128.GreaterThan(Vector128.Create(-1), Vector128<int>.One), Vector128<int>.One, Vector128<int>.Zero));
        Show("byte 200 > 100", Vector128.ConditionalSelect(Vector128.GreaterThan(Vector128.Create((byte)200), Vector128.Create((byte)100)), Vector128<byte>.One, Vector128<byte>.Zero));
        Show("byte 200 <= 100", Vector128.ConditionalSelect(Vector128.LessThanOrEqual(Vector128.Create((byte)200), Vector128.Create((byte)100)), Vector128<byte>.One, Vector128<byte>.Zero));
        Show("sbyte -56 > 100", Vector128.ConditionalSelect(Vector128.GreaterThan(Vector128.Create((sbyte)-56), Vector128.Create((sbyte)100)), Vector128<sbyte>.One, Vector128<sbyte>.Zero));
        Show("ushort 40000 > 100", Vector128.ConditionalSelect(Vector128.GreaterThan(Vector128.Create((ushort)40000), Vector128.Create((ushort)100)), Vector128<ushort>.One, Vector128<ushort>.Zero));
        Show("ushort 40000 >= 40000", Vector128.ConditionalSelect(Vector128.GreaterThanOrEqual(Vector128.Create((ushort)40000), Vector128.Create((ushort)40000)), Vector128<ushort>.One, Vector128<ushort>.Zero));
        Show("ulong max > 1", Vector128.ConditionalSelect(Vector128.GreaterThan(Vector128.Create(ulong.MaxValue), Vector128<ulong>.One), Vector128<ulong>.One, Vector128<ulong>.Zero));
        Show("long min < -1", Vector128.ConditionalSelect(Vector128.LessThan(Vector128.Create(long.MinValue), Vector128.Create(-1L)), Vector128<long>.One, Vector128<long>.Zero));
        Show("min(uint max, 1)", Vector128.Min(Vector128.Create(uint.MaxValue), Vector128<uint>.One));
        Show("max(ushort max, 1)", Vector128.Max(Vector128.Create(ushort.MaxValue), Vector128<ushort>.One));
        Show("min(sbyte -128, 1)", Vector128.Min(Vector128.Create((sbyte)-128), Vector128<sbyte>.One));
        Show("max(long min, -1)", Vector128.Max(Vector128.Create(long.MinValue), Vector128.Create(-1L)));
        Show("min(ulong max, 1)", Vector128.Min(Vector128.Create(ulong.MaxValue), Vector128<ulong>.One));
    }

    // Floats: what is not a number, the two zeros, and sums that depend on their order.
    private static void Floats()
    {
        Console.WriteLine("-- Vector128 floats");
        float none = 0;
        float nan = none / none;
        Vector128<float> a = Vector128.Create(Wide(new float[] { 1.5f, nan, -0.0f, 1e30f }));
        Vector128<float> b = Vector128.Create(Wide(new float[] { nan, 2.5f, 0.0f, 1e30f }));
        Vector128<float> one = Vector128<float>.One;
        Vector128<float> zero = Vector128<float>.Zero;
        int last = Vector128<float>.Count - 1;

        Vector128<float> same = a;
        Console.WriteLine("a == same: " + (a == same) + ", any: " + Vector128.EqualsAny(a, same));
        Show("select(a == a, one, zero)", Vector128.ConditionalSelect(Vector128.Equals(a, a), one, zero));
        Show("select(a < b, one, zero)", Vector128.ConditionalSelect(Vector128.LessThan(a, b), one, zero));
        Show("select(a >= b, one, zero)", Vector128.ConditionalSelect(Vector128.GreaterThanOrEqual(a, b), one, zero));
        Console.WriteLine("1 / -a: " + (1 / (-a)[last]) + ", 1 / abs(a): " + (1 / Vector128.Abs(a)[last]));
        Show("a * a", Vector128.Create(1e30f) * Vector128.Create(1e30f));
        Show("1 / 0", one / zero);

        Vector128<float> parts = Vector128.Create(Wide(new float[] { 1e8f, 1.0f, -1e8f, 1.0f }));
        Console.WriteLine("sum in order: " + Vector128.Sum(parts));
        Console.WriteLine("dot in order: " + Vector128.Dot(parts, one));

        Vector128<double> d = Vector128.Create(Wide(new double[] { 2.0, 0.1 }));
        Show("sqrt", Vector128.Sqrt(d));
        Show("d * d - d", d * d - d);
        Show("sqrt(float)", Vector128.Sqrt(Vector128.Create(2.0f)));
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

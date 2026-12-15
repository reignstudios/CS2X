using System;
using System.Numerics;

// Vector<T> with every element type: what a program prints must be the same with SIMD, without
// it (cs2x --no-simd), as strict C89 and with every C compiler.

public class Holder
{
    public int Before;
    public Vector<float> Floats;
    public byte Between;
    public Vector<long> Longs;
    public string Name;
}

public struct Pair
{
    public byte Tag;
    public Vector<double> Value;
}

public static class Program
{
    private static void Show<T>(string name, Vector<T> vector) where T : struct
    {
        Console.WriteLine(name + " = " + vector.ToString());
    }

    private static Vector<T> Ramp<T>(T[] values) where T : struct
    {
        return new Vector<T>(values);
    }

    // The values over and over, as many as a vector has elements: how wide a Vector<T> is depends
    // on the build (128 bits, and 256 or 512 for a build with AVX2 or AVX-512).
    private static T[] Wide<T>(T[] values) where T : struct
    {
        T[] wide = new T[Vector<T>.Count];
        for (int i = 0; i < wide.Length; i++) wide[i] = values[i % values.Length];
        return wide;
    }

    // The same operations for every element type: written once, a copy for each.
    private static void Common<T>(string name, T[] first, T[] second, T two) where T : struct
    {
        first = Wide(first);
        second = Wide(second);
        Vector<T> a = new Vector<T>(first, 0);
        Vector<T> b = new Vector<T>(second, 0);

        Console.WriteLine("-- " + name + " (" + Vector<T>.Count + " elements)");
        Show("a", a);
        Show("b", b);
        Show("zero", Vector<T>.Zero);
        Show("one", Vector<T>.One);
        Show("a + b", a + b);
        Show("a - b", a - b);
        Show("a * b", a * b);
        Show("a * 2", a * two);
        Show("2 * a", two * a);
        Show("a / 2", a / two);
        Show("a / b|1", a / (b | Vector<T>.One));
        Show("-a", -a);
        Show("abs(a - b)", Vector.Abs(a - b));
        Show("min", Vector.Min(a, b));
        Show("max", Vector.Max(a, b));
        Show("sqrt(abs(a))", Vector.SquareRoot(Vector.Abs(a)));
        Console.WriteLine("sum(a) = " + Vector.Sum(a));
        Console.WriteLine("dot(a, b) = " + Vector.Dot(a, b));

        Vector<T> less = Vector.LessThan(a, b);
        Show("select(a < b, a, b)", Vector.ConditionalSelect(less, a, b));
        Show("select(a <= b, one, zero)", Vector.ConditionalSelect(Vector.LessThanOrEqual(a, b), Vector<T>.One, Vector<T>.Zero));
        Show("select(a > b, one, zero)", Vector.ConditionalSelect(Vector.GreaterThan(a, b), Vector<T>.One, Vector<T>.Zero));
        Show("select(a >= b, one, zero)", Vector.ConditionalSelect(Vector.GreaterThanOrEqual(a, b), Vector<T>.One, Vector<T>.Zero));
        Show("select(a == b, one, zero)", Vector.ConditionalSelect(Vector.Equals(a, b), Vector<T>.One, Vector<T>.Zero));
        Console.WriteLine("less: all " + Vector.LessThanAll(a, b) + ", any " + Vector.LessThanAny(a, b));
        Console.WriteLine("less or equal: all " + Vector.LessThanOrEqualAll(a, b) + ", any " + Vector.LessThanOrEqualAny(a, b));
        Console.WriteLine("greater: all " + Vector.GreaterThanAll(a, b) + ", any " + Vector.GreaterThanAny(a, b));
        Console.WriteLine("greater or equal: all " + Vector.GreaterThanOrEqualAll(a, b) + ", any " + Vector.GreaterThanOrEqualAny(a, b));
        Console.WriteLine("equals: all " + Vector.EqualsAll(a, b) + ", any " + Vector.EqualsAny(a, b));
        Vector<T> same = new Vector<T>(first, 0);
        Console.WriteLine("a == same: " + (a == same) + ", a == b: " + (a == b) + ", a != b: " + (a != b) + ", Equals: " + a.Equals(b));

        Show("a & mask", a & less);
        Show("a | zero", a | Vector<T>.Zero);
        Show("a ^ a", a ^ a);
        Show("and not", Vector.AndNot(a, less));
        Console.WriteLine("~zero == all bits set: " + Vector.EqualsAll(Vector.Equals(~Vector<T>.Zero, Vector<T>.AllBitsSet), Vector.Equals(a, a)));

        Show("with element", Vector.WithElement(a, Vector<T>.Count - 1, two));
        Console.WriteLine("first " + a[0] + ", last " + a[Vector<T>.Count - 1]);

        T[] copy = new T[Vector<T>.Count + 2];
        (a + b).CopyTo(copy, 1);
        string text = "";
        for (int i = 0; i < copy.Length; i++) text = text + (i == 0 ? "" : " ") + copy[i];
        Console.WriteLine("copied: " + text);
        Console.WriteLine("hash equal: " + (a.GetHashCode() == Ramp(first).GetHashCode()));
    }

    // Integers wrap around where a result does not fit, as in C#.
    private static void Wrapping()
    {
        Console.WriteLine("-- wrapping");
        Show("int max + 1", new Vector<int>(int.MaxValue) + Vector<int>.One);
        Show("int min - 1", new Vector<int>(int.MinValue) - Vector<int>.One);
        Show("-int min", -new Vector<int>(int.MinValue));
        Show("abs(int min)", Vector.Abs(new Vector<int>(int.MinValue)));
        Show("int 65537 * 65537", new Vector<int>(65537) * new Vector<int>(65537));
        Show("ushort 65535 * 65535", new Vector<ushort>(65535) * new Vector<ushort>(65535));
        Show("short 300 * 300", new Vector<short>(300) * new Vector<short>(300));
        Show("sbyte 100 + 100", new Vector<sbyte>(100) + new Vector<sbyte>(100));
        Show("sbyte -128 - 1", new Vector<sbyte>(-128) - Vector<sbyte>.One);
        Show("byte 200 + 100", new Vector<byte>(200) + new Vector<byte>(100));
        Show("byte 16 * 17", new Vector<byte>(16) * new Vector<byte>(17));
        Show("-byte 1", -Vector<byte>.One);
        Show("uint 0 - 1", Vector<uint>.Zero - Vector<uint>.One);
        Show("long max + 1", new Vector<long>(long.MaxValue) + Vector<long>.One);
        Show("long * long", new Vector<long>(4000000000L) * new Vector<long>(4000000000L));
        Show("ulong 0 - 1", Vector<ulong>.Zero - Vector<ulong>.One);
        Show("uint max > 1", Vector.ConditionalSelect(Vector.GreaterThan(new Vector<uint>(uint.MaxValue), Vector<uint>.One), Vector<uint>.One, Vector<uint>.Zero));
        Show("int -1 > 1", Vector.ConditionalSelect(Vector.GreaterThan(new Vector<int>(-1), Vector<int>.One), Vector<int>.One, Vector<int>.Zero));
        Show("byte 200 > 100", Vector.ConditionalSelect(Vector.GreaterThan(new Vector<byte>(200), new Vector<byte>(100)), Vector<byte>.One, Vector<byte>.Zero));
        Show("sbyte -56 > 100", Vector.ConditionalSelect(Vector.GreaterThan(new Vector<sbyte>(-56), new Vector<sbyte>(100)), Vector<sbyte>.One, Vector<sbyte>.Zero));
        Show("ulong max > 1", Vector.ConditionalSelect(Vector.GreaterThan(new Vector<ulong>(ulong.MaxValue), Vector<ulong>.One), Vector<ulong>.One, Vector<ulong>.Zero));
        Show("min(uint max, 1)", Vector.Min(new Vector<uint>(uint.MaxValue), Vector<uint>.One));
        Show("max(ushort max, 1)", Vector.Max(new Vector<ushort>(ushort.MaxValue), Vector<ushort>.One));
        Show("max(long min, -1)", Vector.Max(new Vector<long>(long.MinValue), new Vector<long>(-1)));
    }

    // Floats: what is not a number, the two zeros, and sums that depend on their order.
    private static void Floats()
    {
        Console.WriteLine("-- floats");
        float zero = 0;
        float nan = zero / zero;
        float[] values = Wide(new float[] { 1.5f, nan, -0.0f, 1e30f });
        float[] others = Wide(new float[] { nan, 2.5f, 0.0f, 1e30f });
        Vector<float> a = new Vector<float>(values, 0);
        Vector<float> b = new Vector<float>(others, 0);

        Vector<float> same = new Vector<float>(values, 0);
        Console.WriteLine("a == same: " + (a == same) + ", any: " + Vector.EqualsAny(a, same));
        Show("select(a == a, one, zero)", Vector.ConditionalSelect(Vector.Equals(a, a), Vector<float>.One, Vector<float>.Zero));
        Show("select(a < b, one, zero)", Vector.ConditionalSelect(Vector.LessThan(a, b), Vector<float>.One, Vector<float>.Zero));
        Show("select(a >= b, one, zero)", Vector.ConditionalSelect(Vector.GreaterThanOrEqual(a, b), Vector<float>.One, Vector<float>.Zero));
        Vector<float> smaller = Vector.Min(a, b);
        Vector<float> larger = Vector.Max(a, b);
        Console.WriteLine("min: " + float.IsNaN(smaller[0]) + " " + smaller[1] + " " + (1 / smaller[2]) + " " + smaller[3]);
        Console.WriteLine("max: " + float.IsNaN(larger[0]) + " " + larger[1] + " " + (1 / larger[2]) + " " + larger[3]);
        Console.WriteLine("1 / -(-0): " + (1 / (-a)[2]) + ", 1 / abs(-0): " + (1 / Vector.Abs(a)[2]));
        Show("a * a", new Vector<float>(1e30f) * new Vector<float>(1e30f));
        Show("1 / 0", Vector<float>.One / Vector<float>.Zero);

        float[] parts = Wide(new float[] { 1e8f, 1.0f, -1e8f, 1.0f });
        Console.WriteLine("sum in order: " + Vector.Sum(new Vector<float>(parts, 0)));
        Console.WriteLine("dot in order: " + Vector.Dot(new Vector<float>(parts, 0), Vector<float>.One));

        double[] doubles = Wide(new double[] { 2.0, 0.1 });
        Vector<double> d = new Vector<double>(doubles, 0);
        Show("sqrt", Vector.SquareRoot(d));
        Show("d * d - d", d * d - d);
        Show("sqrt(float)", Vector.SquareRoot(new Vector<float>(2.0f)));
    }

    // Vectors in objects, structs and arrays: the collector must put them where a SIMD
    // register can be loaded from, and keep the references next to them.
    private static void Storage()
    {
        Console.WriteLine("-- storage");
        Holder[] holders = new Holder[40];
        for (int i = 0; i < holders.Length; i++)
        {
            Holder holder = new Holder();
            holder.Before = i;
            holder.Floats = new Vector<float>(i) * new Vector<float>(0.5f);
            holder.Between = (byte)i;
            holder.Longs = new Vector<long>(i) * new Vector<long>(1000000007L);
            holder.Name = "holder " + i;
            holders[i] = holder;
        }
        GC.Collect();

        Vector<float> floats = Vector<float>.Zero;
        Vector<long> longs = Vector<long>.Zero;
        int names = 0;
        for (int i = 0; i < holders.Length; i++)
        {
            floats += holders[i].Floats;
            longs += holders[i].Longs;
            names += holders[i].Name.Length + holders[i].Before + holders[i].Between;
        }
        Show("floats", floats);
        Show("longs", longs);
        Console.WriteLine("names " + names);

        Vector<int>[] array = new Vector<int>[9];
        for (int i = 0; i < array.Length; i++) array[i] = new Vector<int>(i + 1);
        Vector<int> product = Vector<int>.One;
        for (int i = 0; i < array.Length; i++) product *= array[i];
        Show("product", product);
        Show("default element", (new Vector<short>[3])[1]);

        Pair[] pairs = new Pair[5];
        for (int i = 0; i < pairs.Length; i++)
        {
            pairs[i].Tag = (byte)(i + 1);
            pairs[i].Value = new Vector<double>(i * 0.25);
        }
        Vector<double> total = Vector<double>.Zero;
        int tags = 0;
        for (int i = 0; i < pairs.Length; i++)
        {
            total += pairs[i].Value;
            tags += pairs[i].Tag;
        }
        Show("pairs", total);
        Console.WriteLine("tags " + tags);

        Show("default", default(Vector<ushort>));
    }

    // A loop over an array a vector at a time, and the rest of the array element by element.
    private static void Loop()
    {
        Console.WriteLine("-- loop");
        float[] left = new float[19];
        float[] right = new float[19];
        float[] result = new float[19];
        for (int i = 0; i < left.Length; i++)
        {
            left[i] = i * 0.5f;
            right[i] = 20 - i;
        }

        int index = 0;
        for (; index <= left.Length - Vector<float>.Count; index += Vector<float>.Count)
        {
            Vector<float> sum = new Vector<float>(left, index) * new Vector<float>(right, index) + new Vector<float>(1.0f);
            sum.CopyTo(result, index);
        }
        for (; index < left.Length; index++) result[index] = left[index] * right[index] + 1.0f;

        string text = "";
        for (int i = 0; i < result.Length; i++) text = text + (i == 0 ? "" : " ") + result[i];
        Console.WriteLine(text);
    }

    public static void Main()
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
        Storage();
        Loop();
        Console.WriteLine("done");
    }
}

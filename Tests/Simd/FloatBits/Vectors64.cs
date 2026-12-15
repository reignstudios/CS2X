using System;
using System.Runtime.Intrinsics;

// The operators on bits of Vector64<float> and Vector64<double>: every target that can read the
// bits of a float has them (the BrightScript target cannot, and refuses the program). The
// files for the other vector types are this one with the other type.

public static class Bits64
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

    private static Vector64<T> Of<T>(T[] values) where T : struct { return Vector64.Create(values); }
    private static Vector64<T> Of<T>(T[] values, int index) where T : struct { return Vector64.Create(values, index); }
    private static Vector64<T> Fill<T>(T value) where T : struct { return Vector64.Create(value); }

    private static void Bits<T>(string name, T[] first, T[] second, T[] third) where T : struct
    {
        Vector64<T> a = Of(Wide(first));
        Vector64<T> b = Of(Wide(second));
        Vector64<T> c = Of(Wide(third));
        Vector64<T> zero = Vector64<T>.Zero;
        Vector64<T> one = Vector64<T>.One;
        Vector64<T> less = Vector64.LessThan(a, b);

        Console.WriteLine("-- bits of Vector64<" + name + ">");
        Show("a < b", less);
        Show("a & mask", a & less);
        Show("a | mask", a | less);
        Show("and not", Vector64.AndNot(a, less));
        Show("a | zero", a | zero);
        Show("a ^ a", a ^ a);
        Show("(a ^ b) ^ b", (a ^ b) ^ b);
        Show("a & c", a & c);
        Show("a | c", a | c);
        Show("a ^ c", a ^ c);
        Show("named", Vector64.Xor(Vector64.BitwiseOr(a, c), Vector64.BitwiseAnd(a, c)));
        Show("~(~a)", Vector64.OnesComplement(~a));
        Show("~mask", ~less);
        Show("select(~zero, one, zero)", Vector64.ConditionalSelect(~zero, one, zero));
        Show("select(all bits set, a, b)", Vector64.ConditionalSelect(Vector64<T>.AllBitsSet, a, b));
        Show("select(mask, a, b)", Vector64.ConditionalSelect(less, a, b));
        Show("select(~mask, a, b)", Vector64.ConditionalSelect(~less, a, b));
        Show("select(c, a, zero)", Vector64.ConditionalSelect(c, a, zero));
        Show("select(zero, a, b)", Vector64.ConditionalSelect(zero, a, b));
    }

    public static void Run()
    {
        Bits("float", new float[] { 1.5f, -2.25f, 300.0f, -0.125f }, new float[] { 3.0f, -2.25f, -5.5f, 64.0f }, new float[] { 1.75f, -3.0f, 448.0f, -0.1875f });
        Bits("double", new double[] { 1.5, -2.25 }, new double[] { 3.0, -2.25 }, new double[] { 1.75, -3.0 });
    }
}

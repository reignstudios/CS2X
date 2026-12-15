using System;
using System.Runtime.Intrinsics;

// The operators on bits of Vector512<float> and Vector512<double>: every target that can read the
// bits of a float has them (the BrightScript target cannot, and refuses the program). The
// files for the other vector types are this one with the other type.

public static class Bits512
{
    private static void Show<T>(string name, Vector512<T> vector) where T : struct
    {
        Console.WriteLine(name + " = " + vector.ToString());
    }

    // The values over and over, as many as a vector has elements.
    private static T[] Wide<T>(T[] values) where T : struct
    {
        T[] wide = new T[Vector512<T>.Count];
        for (int i = 0; i < wide.Length; i++) wide[i] = values[i % values.Length];
        return wide;
    }

    private static Vector512<T> Of<T>(T[] values) where T : struct { return Vector512.Create(values); }
    private static Vector512<T> Of<T>(T[] values, int index) where T : struct { return Vector512.Create(values, index); }
    private static Vector512<T> Fill<T>(T value) where T : struct { return Vector512.Create(value); }

    private static void Bits<T>(string name, T[] first, T[] second, T[] third) where T : struct
    {
        Vector512<T> a = Of(Wide(first));
        Vector512<T> b = Of(Wide(second));
        Vector512<T> c = Of(Wide(third));
        Vector512<T> zero = Vector512<T>.Zero;
        Vector512<T> one = Vector512<T>.One;
        Vector512<T> less = Vector512.LessThan(a, b);

        Console.WriteLine("-- bits of Vector512<" + name + ">");
        Show("a < b", less);
        Show("a & mask", a & less);
        Show("a | mask", a | less);
        Show("and not", Vector512.AndNot(a, less));
        Show("a | zero", a | zero);
        Show("a ^ a", a ^ a);
        Show("(a ^ b) ^ b", (a ^ b) ^ b);
        Show("a & c", a & c);
        Show("a | c", a | c);
        Show("a ^ c", a ^ c);
        Show("named", Vector512.Xor(Vector512.BitwiseOr(a, c), Vector512.BitwiseAnd(a, c)));
        Show("~(~a)", Vector512.OnesComplement(~a));
        Show("~mask", ~less);
        Show("select(~zero, one, zero)", Vector512.ConditionalSelect(~zero, one, zero));
        Show("select(all bits set, a, b)", Vector512.ConditionalSelect(Vector512<T>.AllBitsSet, a, b));
        Show("select(mask, a, b)", Vector512.ConditionalSelect(less, a, b));
        Show("select(~mask, a, b)", Vector512.ConditionalSelect(~less, a, b));
        Show("select(c, a, zero)", Vector512.ConditionalSelect(c, a, zero));
        Show("select(zero, a, b)", Vector512.ConditionalSelect(zero, a, b));
    }

    public static void Run()
    {
        Bits("float", new float[] { 1.5f, -2.25f, 300.0f, -0.125f }, new float[] { 3.0f, -2.25f, -5.5f, 64.0f }, new float[] { 1.75f, -3.0f, 448.0f, -0.1875f });
        Bits("double", new double[] { 1.5, -2.25 }, new double[] { 3.0, -2.25 }, new double[] { 1.75, -3.0 });
    }
}
